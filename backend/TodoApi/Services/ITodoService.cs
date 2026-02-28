using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoItem>> GetAllTodosAsync(CancellationToken cancellationToken = default);
    Task<TodoItem?> GetTodoByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoItem> CreateTodoAsync(CreateTodoDto todoDto, CancellationToken cancellationToken = default);
    Task<TodoItem?> UpdateTodoAsync(int id, UpdateTodoDto todoDto, CancellationToken cancellationToken = default);
    Task<bool> DeleteTodoAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoItem?> ToggleCompleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoItem>> GetTodosByPriorityAsync(PriorityLevel priority, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoItem>> SearchTodosAsync(string searchTerm, CancellationToken cancellationToken = default);
    Task<TodoStatistics> GetStatisticsAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoSummary>> GetTodoSummariesAsync(CancellationToken cancellationToken = default);
}