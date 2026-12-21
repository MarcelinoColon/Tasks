using Domain.Entities;

namespace Application.Interfaces;

public interface IQueue
{
    Task EnqueueAsync(TaskItem taskItem);
}
