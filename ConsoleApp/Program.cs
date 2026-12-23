using Application;
using Application.Interfaces;
using Data;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using ProcessQueue;
using ProcessQueue.Strategies;

var services = new ServiceCollection();

services.AddSingleton<ItemMemoryRepository>();
services.AddSingleton<ISave>(sp => sp.GetRequiredService<ItemMemoryRepository>());
services.AddSingleton<IGet>(sp => sp.GetRequiredService<ItemMemoryRepository>());
services.AddSingleton<ITaskStrategy, HttpTaskStrategy>();
services.AddSingleton<ITaskStrategy>(new FileTaskStrategy(FindRepoRoot(AppContext.BaseDirectory)));
services.AddSingleton<ITaskStrategy, ConsoleTaskStrategy>();
services.AddSingleton<IQueue, TaskProcessQueue>();

services.AddTransient<GetUseCase>();
services.AddTransient<SaveUseCase>();

await using var provider = services.BuildServiceProvider();
var saveUseCase = provider.GetRequiredService<SaveUseCase>();
var getUseCase = provider.GetRequiredService<GetUseCase>();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Crear tarea");
    Console.WriteLine("2. Mostrar tareas");
    Console.WriteLine("3. Salir");
    Console.Write("Seleccione una opción: ");

    switch (Console.ReadLine())
    {
        case "1":
            Console.Write("Nombre: ");
            var name = Console.ReadLine() ?? string.Empty;
            Console.Write("Data: ");
            var data = Console.ReadLine() ?? string.Empty;
            var types = Enum.GetValues<TaskType>();
            for (var i = 0; i < types.Length; i++)
                Console.WriteLine($"{i + 1}. {types[i]}");
            Console.Write("Seleccione el tipo: ");

            try
            {
                if (!int.TryParse(Console.ReadLine(), out var option) || option < 1 || option > types.Length)
                    throw new ArgumentException("El tipo de tarea no es válido.");

                var taskItem = new TaskItem(Guid.NewGuid(), name, false, data, types[option - 1]);
                await saveUseCase.ExecuteAsync(taskItem);
                Console.WriteLine("Tarea creada.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            break;

        case "2":
            var tasks = await getUseCase.ExecuteAsync();
            foreach (var task in tasks)
                Console.WriteLine($"{task.Id} | {task.Name} | Status: {task.Status}");
            break;

        case "3":
            return;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

static string FindRepoRoot(string startDirectory)
{
    var directory = new DirectoryInfo(startDirectory);
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Tasks.slnx")))
        directory = directory.Parent;

    return directory?.FullName ?? Directory.GetCurrentDirectory();
}
