using System.Collections.Concurrent;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Services;

public sealed class TodoService : ITodoService, IDisposable
{
    private readonly ConcurrentDictionary<int, TodoItem> _todos = new();
    private int _nextId = 1;
    private readonly ILogger<TodoService> _logger;
    private readonly Timer _cleanupTimer;
    private bool _disposed;

    public TodoService(ILogger<TodoService> logger)
    {
        _logger = logger;
        
        // .NET 10 periodic timer for cleanup of completed old todos
        _cleanupTimer = new Timer(CleanupOldTodos, null, TimeSpan.FromHours(1), TimeSpan.FromHours(1));
    }

    public Task<IEnumerable<TodoItem>> GetAllTodosAsync(CancellationToken cancellationToken = default)
    {
        var todos = _todos.Values
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
            .AsEnumerable();
        
        return Task.FromResult(todos);
    }

    public Task<TodoItem?> GetTodoByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _todos.TryGetValue(id, out var todo);
        return Task.FromResult(todo);
    }

    public Task<IEnumerable<TodoSummary>> GetTodoSummariesAsync(CancellationToken cancellationToken = default)
    {
        var summaries = _todos.Values
            .Select(t => new TodoSummary(t.Id, t.Title, t.IsCompleted, t.Priority))
            .OrderByDescending(s => s.Priority)
            .AsEnumerable();
        
        return Task.FromResult(summaries);
    }

    public Task<TodoItem> CreateTodoAsync(CreateTodoDto todoDto, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(todoDto.Title, nameof(todoDto.Title));

        var todo = new TodoItem
        {
            Id = _nextId++,
            Title = todoDto.Title,
            Description = todoDto.Description,
            CreatedAt = DateTime.UtcNow,
            DueDate = todoDto.DueDate,
            Priority = todoDto.Priority
        };

        if (!_todos.TryAdd(todo.Id, todo))
        {
            throw new InvalidOperationException($"Failed to create todo with title: {todoDto.Title}");
        }

        _logger.LogInformation("Created todo with ID: {Id}, Title: {Title}", todo.Id, todo.Title);
        return Task.FromResult(todo);
    }

    public Task<TodoItem?> UpdateTodoAsync(int id, UpdateTodoDto todoDto, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(todoDto.Title, nameof(todoDto.Title));

        if (!_todos.TryGetValue(id, out var existingTodo))
        {
            return Task.FromResult<TodoItem?>(null);
        }

        var updatedTodo = new TodoItem
        {
            Id = existingTodo.Id,
            Title = todoDto.Title,
            Description = todoDto.Description,
            IsCompleted = todoDto.IsCompleted,
            CreatedAt = existingTodo.CreatedAt,
            DueDate = todoDto.DueDate,
            Priority = todoDto.Priority,
            Tags = todoDto.Tags ?? []
        };

        if (_todos.TryUpdate(id, updatedTodo, existingTodo))
        {
            _logger.LogInformation("Updated todo with ID: {Id}", id);
            return Task.FromResult<TodoItem?>(updatedTodo);
        }

        return Task.FromResult<TodoItem?>(null);
    }

    public Task<bool> DeleteTodoAsync(int id, CancellationToken cancellationToken = default)
    {
        var removed = _todos.TryRemove(id, out _);
        
        if (removed)
        {
            _logger.LogInformation("Deleted todo with ID: {Id}", id);
        }
        
        return Task.FromResult(removed);
    }

    public Task<TodoItem?> ToggleCompleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_todos.TryGetValue(id, out var existingTodo))
        {
            return Task.FromResult<TodoItem?>(null);
        }

        var updatedTodo = new TodoItem
        {
            Id = existingTodo.Id,
            Title = existingTodo.Title,
            Description = existingTodo.Description,
            IsCompleted = !existingTodo.IsCompleted,
            CreatedAt = existingTodo.CreatedAt,
            DueDate = existingTodo.DueDate,
            Priority = existingTodo.Priority,
            Tags = existingTodo.Tags
        };

        if (_todos.TryUpdate(id, updatedTodo, existingTodo))
        {
            _logger.LogInformation("Toggled todo {Id} completion to: {IsCompleted}", 
                id, updatedTodo.IsCompleted);
            return Task.FromResult<TodoItem?>(updatedTodo);
        }

        return Task.FromResult<TodoItem?>(null);
    }

    public Task<IEnumerable<TodoItem>> GetTodosByPriorityAsync(PriorityLevel priority, CancellationToken cancellationToken = default)
    {
        var todos = _todos.Values
            .Where(t => t.Priority == priority)
            .OrderBy(t => t.DueDate ?? DateTime.MaxValue)
            .AsEnumerable();
        
        return Task.FromResult(todos);
    }

    private void CleanupOldTodos(object? state)
    {
        try
        {
            var oldDate = DateTime.UtcNow.AddDays(-30);
            var oldCompletedTodos = _todos.Values
                .Where(t => t.IsCompleted && t.CreatedAt < oldDate)
                .Select(t => t.Id)
                .ToList();

            foreach (var id in oldCompletedTodos)
            {
                _todos.TryRemove(id, out _);
                _logger.LogInformation("Cleaned up old completed todo: {Id}", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during cleanup of old todos");
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _cleanupTimer?.Dispose();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }
}