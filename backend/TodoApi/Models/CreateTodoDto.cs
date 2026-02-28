namespace TodoApi.Models;

public record class CreateTodoDto(
    string Title,
    string Description = "",
    DateTime? DueDate = null,
    PriorityLevel Priority = PriorityLevel.Medium);