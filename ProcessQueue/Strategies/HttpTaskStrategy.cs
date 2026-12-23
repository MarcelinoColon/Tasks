using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace ProcessQueue.Strategies;

public class HttpTaskStrategy : ITaskStrategy
{
    private static readonly HttpClient _httpClient = new();

    public TaskType Type => TaskType.HTTP;

    public async Task<bool> ExecuteAsync(TaskItem taskItem)
    {
        using var response = await _httpClient.GetAsync(taskItem.Data);
        await Console.Out.WriteLineAsync($"Status code: {(int)response.StatusCode} {response.StatusCode}");
        return response.IsSuccessStatusCode;
    }
}
