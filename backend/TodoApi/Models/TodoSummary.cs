namespace TodoApi.Models;

public readonly record struct TodoSummary(
    int Id,
    string Title,
    bool IsCompleted,
    PriorityLevel Priority,
    DateTime? DueDate);