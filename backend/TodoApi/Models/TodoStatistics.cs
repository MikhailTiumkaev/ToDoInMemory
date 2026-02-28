namespace TodoApi.Models;

public readonly record struct TodoStatistics(
    int TotalCount,
    int CompletedCount,
    int PendingCount,
    int OverdueCount,
    int CriticalCount,
    double CompletionRate);