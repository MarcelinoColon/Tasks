using System.Threading.Channels;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace ProcessQueue;

public class TaskProcessQueue : IQueue, IAsyncDisposable
{
    private static readonly HttpClient _httpClient = new();
    private readonly Channel<TaskItem> _channel = Channel.CreateUnbounded<TaskItem>(new UnboundedChannelOptions { SingleReader = true });
    private readonly ISave _save;
    private readonly Task _worker;

    public TaskProcessQueue(ISave save)
    {
        _save = save;
        _worker = Task.Run(ProcessAsync);
    }

    public async Task EnqueueAsync(TaskItem taskItem)
    {
        if (taskItem.Type != TaskType.HTTP)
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

                if (await SendGetRequestAsync(taskItem.Data))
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

    private async Task<bool> SendGetRequestAsync(string url)
    {
        using var response = await _httpClient.GetAsync(url);
        await Console.Out.WriteLineAsync($"Status code: {(int)response.StatusCode} {response.StatusCode}");
        return response.IsSuccessStatusCode;
    }
}
