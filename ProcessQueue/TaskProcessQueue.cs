using System.Threading.Channels;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace ProcessQueue;

public class TaskProcessQueue : IQueue, IAsyncDisposable
{
    private readonly Channel<TaskItem> _channel = Channel.CreateUnbounded<TaskItem>(new UnboundedChannelOptions { SingleReader = true });
    private readonly ISave _save;
    private readonly IReadOnlyDictionary<TaskType, ITaskStrategy> _strategies;
    private readonly Task _worker;

    public TaskProcessQueue(ISave save, IEnumerable<ITaskStrategy> strategies)
    {
        _save = save;
        _strategies = strategies.ToDictionary(strategy => strategy.Type);
        _worker = Task.Run(ProcessAsync);
    }

    public async Task EnqueueAsync(TaskItem taskItem)
    {
        if (!_strategies.ContainsKey(taskItem.Type))
            throw new NotSupportedException($"Task type '{taskItem.Type}' is not supported.");

        await _channel.Writer.WriteAsync(taskItem);
    }

    private async Task ProcessAsync()
    {
        await foreach (var taskItem in _channel.Reader.ReadAllAsync())
        {
            try
            {
                await Console.Out.WriteLineAsync(taskItem.Data);

                if (await _strategies[taskItem.Type].ExecuteAsync(taskItem))
                {
                    taskItem.Status = true;
                    await _save.SaveAsync(taskItem);
                }
            }
            catch (Exception ex)
            {
                await Console.Out.WriteLineAsync($"Error processing task '{taskItem.Id}': {ex.Message}");
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        _channel.Writer.TryComplete();
        await _worker;
    }
}
