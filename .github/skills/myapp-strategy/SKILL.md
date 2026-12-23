---
name: myapp-strategy
description: Adds a new ITaskStrategy implementation for a TaskType in the Tasks solution (enum member, strategy class in ProcessQueue/Strategies, DI registration in ConsoleApp/Program.cs). Use when asked to add a new task type or strategy.
---

# myapp-strategy

## Information needed

Confirm these before editing:

- **Name**: the strategy class name (for example `EmailTaskStrategy`) and the enum member it uses (for example `Email`).
- **Behavior**: what `ExecuteAsync` does with `TaskItem` (`Name`, `Data`, `Id`). It should return `true` on success and `false` otherwise.
- **Dependencies**: whether it needs constructor arguments, such as an output folder or a URL. If it does, register an instance in `Program.cs` instead of a type.

## Steps

1. Add the member to `Domain\Enums\TaskType.cs`.
2. Create `ProcessQueue\Strategies\<Name>TaskStrategy.cs` in namespace `ProcessQueue.Strategies`:
   - Implement `Application.Interfaces.ITaskStrategy`.
   - `public TaskType Type => TaskType.<Member>;`
   - `public async Task<bool> ExecuteAsync(TaskItem taskItem)`
   - Do not inject `ISave`. `TaskProcessQueue` sets `Status` and saves when `ExecuteAsync` returns `true`.
3. Register it in `ConsoleApp\Program.cs` with `services.AddSingleton<ITaskStrategy, <Name>TaskStrategy>();`, or with an instance if it has constructor arguments.
4. Do not change `TaskProcessQueue`. It maps strategies by `Type` through `IEnumerable<ITaskStrategy>`.
5. Add one strategy per `TaskType`. A duplicate throws in `ToDictionary`.
6. Update the `ProcessQueue` bullet in `.github\copilot-instructions.md`.
7. Run `dotnet build Tasks.slnx`. If the app is running under the debugger, restart it so the change applies.

## Example

Request: "Add an Email task type that logs the message to the console."

- `TaskType.cs`: add `Email` after `File`.
- `ProcessQueue\Strategies\EmailTaskStrategy.cs`:

```csharp
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace ProcessQueue.Strategies;

public class EmailTaskStrategy : ITaskStrategy
{
	public TaskType Type => TaskType.Email;

	public async Task<bool> ExecuteAsync(TaskItem taskItem)
	{
		await Console.Out.WriteLineAsync($"Email to {taskItem.Name}: {taskItem.Data}");
		return true;
	}
}
```

- `Program.cs`: add `services.AddSingleton<ITaskStrategy, EmailTaskStrategy>();`.
- The menu lists `Email` automatically, because it is generated from `TaskType`.
