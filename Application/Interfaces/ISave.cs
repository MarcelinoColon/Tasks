using Domain.Entities;

namespace Application.Interfaces;

public interface ISave
{
    Task SaveAsync(TaskItem taskItem);
}
