using Application.Interfaces;
using Domain.Entities;

namespace Application;

public class SaveUseCase
{
    private readonly ISave _save;
    private readonly IQueue _queue;

    public SaveUseCase(ISave save, IQueue queue)
    {
        _save = save;
        _queue = queue;
    }

    public async Task ExecuteAsync(TaskItem taskItem)
    {
        await _save.SaveAsync(taskItem);
        await _queue.EnqueueAsync(taskItem);
    }
}
