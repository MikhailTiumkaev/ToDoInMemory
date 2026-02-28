using System.Text.Json.Serialization;

namespace TodoApi.Models;

public class TodoItem
{
    public required int Id { get; init; }
    public required string Title { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public PriorityLevel Priority { get; set; }
    public HashSet<string> Tags { get; set; } = [];
    
    [JsonIgnore]
    public bool IsOverdue => DueDate < DateTime.UtcNow && !IsCompleted;
    
    [JsonIgnore]
    public TimeSpan? TimeUntilDue => DueDate?.Subtract(DateTime.UtcNow);
}