using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;
    
public record class UpdateTodoDto(
    [property: Required, StringLength(200, MinimumLength = 3)] string Title,
    string Description,
    bool IsCompleted,
    DateTime? DueDate,
    PriorityLevel Priority,
    HashSet<string>? Tags,
    int? EstimatedHours);