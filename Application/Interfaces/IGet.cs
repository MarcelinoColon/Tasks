using Domain.Entities;

namespace Application.Interfaces;

public interface IGet
{
    Task<IEnumerable<TaskItem>> GetAsync();
}
