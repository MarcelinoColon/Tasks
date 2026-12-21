using Application.Interfaces;
using Domain.Entities;

namespace Data;

public class ItemMemoryRepository : ISave, IGet
{
    private readonly List<TaskItem> _items = [];
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public async Task SaveAsync(TaskItem taskItem)
    {
        await _semaphore.WaitAsync();

        try
        {
            var index = _items.FindIndex(item => item.Id == taskItem.Id);

            if (index >= 0)
                _items[index] = taskItem;
            else
                _items.Add(taskItem);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<IEnumerable<TaskItem>> GetAsync()
    {
        await _semaphore.WaitAsync();

        try
        {
            return _items.ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
