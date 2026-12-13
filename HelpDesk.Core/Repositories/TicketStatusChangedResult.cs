namespace Project.Repositories;

public enum TicketStatusChangedResult
{
    Changed,
    RequestNotFound,
    StatusChanged,
    TargetStatusNotFound,
    ChangedByNotFound
}