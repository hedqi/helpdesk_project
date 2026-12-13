namespace Project.Models;

public sealed class TicketListItem
{
    public Request SourceRequest { get; init; } = null!;

    public int Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string EquipmentLabel { get; init; } = string.Empty;

    public string StatusLabel { get; init; } = string.Empty;

    public string PriorityLabel { get; init; } = string.Empty;

    public DateTimeOffset CreatedAt { get; init; }

    public string CreatedAtLabel =>
        CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

    public string ExecutorName { get; init; } = string.Empty;

    public DateTimeOffset? SlaDeadline { get; init; }

    public string SlaDeadlineLabel =>
        SlaDeadline?.ToLocalTime().ToString("dd.MM.yyyy HH:mm") ?? "—";

    public static TicketListItem FromRequest(Request request)
    {
        return new TicketListItem
        {
            SourceRequest = request,
            Id = request.Id,
            Title = request.Title,

            EquipmentLabel =
                $"{request.Equipment.InventoryNumber} — {request.Equipment.Name}",

            StatusLabel = request.Status.Name,

            PriorityLabel = request.Priority switch
            {
                Enums.Priority.Critical => "Критический",
                Enums.Priority.High => "Высокий",
                Enums.Priority.Normal => "Обычный",
                Enums.Priority.Low => "Низкий",
                _ => "Неизвестный"
            },

            CreatedAt = request.CreatedAt,

            ExecutorName =
                request.Executor?.FullName ?? "Не назначен",

            SlaDeadline = request.SlaDeadline
        };
    }
}