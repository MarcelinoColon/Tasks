using Application;
using Application.Interfaces;
using Data;
using Domain.Entities;
using Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using ProcessQueue;

var services = new ServiceCollection();

services.AddSingleton<ItemMemoryRepository>();
services.AddSingleton<ISave>(sp => sp.GetRequiredService<ItemMemoryRepository>());
services.AddSingleton<IGet>(sp => sp.GetRequiredService<ItemMemoryRepository>());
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

            try
            {
                var taskItem = new TaskItem(Guid.NewGuid(), name, false, data, TaskType.HTTP);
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
