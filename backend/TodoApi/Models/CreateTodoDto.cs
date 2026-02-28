using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public record class CreateTodoDto(
    [param: Required, StringLength(200, MinimumLength = 3)] string Title,
    string Description = "",
    DateTime? DueDate = null,
    PriorityLevel Priority = PriorityLevel.Medium,
    HashSet<string>? Tags = null,
    int? EstimatedHours = null);