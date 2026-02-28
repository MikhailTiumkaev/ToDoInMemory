namespace TodoApi.Models;
    
public record class UpdateTodoDto(
    string Title,
    string Description,
    bool IsCompleted,
    DateTime? DueDate,
    PriorityLevel Priority,
    HashSet<string>? Tags);