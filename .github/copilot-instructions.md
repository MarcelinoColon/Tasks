# Copilot Instructions for Tasks

## Repository overview

This is a small .NET 10 console application for creating and listing in-memory tasks. The solution is an intentionally separated, dependency-inverted application:

- `Domain` contains `TaskItem` and `TaskType`; it has no project dependencies.
- `Application` contains the `GetUseCase` and `SaveUseCase` classes plus the `IGet`, `ISave`, and `IQueue` interfaces. It depends only on `Domain`.
- `Data` implements `IGet` and `ISave` with `ItemMemoryRepository`, a process-local list protected by a `SemaphoreSlim`.
- `ProcessQueue` implements `IQueue`; `TaskProcessQueue` writes the task to an unbounded `Channel<TaskItem>` and a background worker reads it, writes the task data to console output and, for `TaskType.HTTP` tasks, sends a GET request to the URL in `Data`. Other task types throw `NotSupportedException` from `EnqueueAsync`.
- `ConsoleApp` is the composition root and executable. `Program.cs` registers dependencies with `Microsoft.Extensions.DependencyInjection`, resolves the use cases, and runs the interactive menu.

The dependency direction is: `ConsoleApp` -> `Application`/`Data`/`ProcessQueue`/`Domain`; `Application` -> `Domain`; `Data` and `ProcessQueue` implement interfaces declared in `Application`.

## Build and run

Use the repository root for solution commands:

```powershell
dotnet restore Tasks.slnx
dotnet build Tasks.slnx
dotnet run --project ConsoleApp/ConsoleApp.csproj
```

To build or run one library directly:

```powershell
dotnet build Application/Application.csproj
dotnet run --project ConsoleApp/ConsoleApp.csproj
```

There is currently no test project, test framework, lint configuration, or CI workflow in the repository. `dotnet test Tasks.slnx` has nothing to execute until a test project is added. Do not invent test commands or add test infrastructure as part of an unrelated change.

## Important behavior

- `SaveUseCase.ExecuteAsync` saves the item through `ISave`, then enqueues it through `IQueue`. `EnqueueAsync` returns once the item is queued; the background worker in `TaskProcessQueue` sets `Status` to `true` and saves the item again through `ISave` when the HTTP request succeeds. Preserve this sequence if changing the use case or adding implementations.
- `ItemMemoryRepository.SaveAsync` updates an existing item when its `Guid` matches and appends a new item otherwise. `GetAsync` returns a snapshot copy of the list.
- `TaskItem` constructor properties enforce validation: IDs cannot be `Guid.Empty`, names and data cannot be null or whitespace, and task types must be a defined `TaskType` enum value.
- `ConsoleApp/Program.cs` handles `ArgumentException` from task creation and reports invalid menu selections to the console.

## Code conventions

- Keep domain types independent of application, infrastructure, and framework concerns.
- Implement application ports (`ISave`, `IGet`, `IQueue`) in infrastructure projects rather than adding persistence or queue behavior to use cases.
- Follow the existing file organization: entities under `Domain/Entities`, enum types under `Domain/Enums`, application interfaces under `Application/Interfaces`, and use cases directly under `Application`.
- Register concrete infrastructure and interface bindings in `ConsoleApp/Program.cs`. The current memory repository is a singleton shared by `ISave` and `IGet` so both interfaces refer to the same in-memory store. `IQueue` is also a singleton so one channel and worker are shared; the composition root disposes the provider with `await using` so the worker drains pending items on exit.
- Preserve async signatures for repository, use-case, and queue operations.
- .NET projects use SDK-style project files, `net10.0`, nullable reference types, and implicit usings. Do not add package or project references that violate the existing dependency direction without updating the composition root and documenting the architectural reason.
