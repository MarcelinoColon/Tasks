using Application.Interfaces;
using Domain.Entities;

namespace Application;

public class GetUseCase
{
    private readonly IGet _get;

    public GetUseCase(IGet get)
    {
        _get = get;
    }

    public Task<IEnumerable<TaskItem>> ExecuteAsync()
    {
        return _get.GetAsync();
    }
}
