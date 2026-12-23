using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace ProcessQueue.Strategies;

public class FileTaskStrategy : ITaskStrategy
{
    private readonly string _outputDirectory;

    public FileTaskStrategy(string outputDirectory)
    {
        _outputDirectory = outputDirectory;
    }

    public TaskType Type => TaskType.File;

    public async Task<bool> ExecuteAsync(TaskItem taskItem)
    {
        await File.WriteAllTextAsync(Path.Combine(_outputDirectory, $"{taskItem.Name}.txt"), taskItem.Data);
        return true;
    }
}
