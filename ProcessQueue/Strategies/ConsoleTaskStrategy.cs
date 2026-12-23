using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace ProcessQueue.Strategies;

public class ConsoleTaskStrategy : ITaskStrategy
{
    public TaskType Type => TaskType.CONSOLE;

    public async Task<bool> ExecuteAsync(TaskItem taskItem)
    {
        await Console.Out.WriteLineAsync(taskItem.Name);
        await Console.Out.WriteLineAsync(taskItem.Data);
        return true;
    }
}
