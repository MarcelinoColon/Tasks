using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface ITaskStrategy
{
    TaskType Type { get; }
    Task<bool> ExecuteAsync(TaskItem taskItem);
}
