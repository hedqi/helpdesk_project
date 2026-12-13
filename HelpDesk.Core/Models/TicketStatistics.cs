namespace Project.Models;

public sealed class TicketStatistics
{
    public IReadOnlyDictionary<string, int> TicketsByStatus { get; init; }
        = new Dictionary<string, int>();

    public TimeSpan? AverageResolutionTime { get; init; }

    public int OverdueTicketsCount { get; init; }
}