using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TodoApi.Models;


public class TodoItem
{
    public required int Id { get; init; }
    
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public required string Title { get; set; }
    
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public PriorityLevel Priority { get; set; }
    public HashSet<string> Tags { get; set; } = [];
    public int? EstimatedHours { get; set; }
    
    [JsonIgnore]
    public bool IsOverdue => DueDate < DateTime.UtcNow && !IsCompleted;
    
    [JsonIgnore]
    public TimeSpan? TimeUntilDue => DueDate?.Subtract(DateTime.UtcNow);
    
    [JsonIgnore]
    public string TimeStatus => (DueDate, IsCompleted) switch
    {
        (null, _) => "No due date",
        (_, true) => "Completed",
        (DateTime due, false) when due < DateTime.UtcNow => "Overdue",
        (DateTime due, false) when due - DateTime.UtcNow < TimeSpan.FromHours(24) => "Due soon",
        (DateTime due, false) => $"Due in {(due - DateTime.UtcNow).Days} days"
    };
}