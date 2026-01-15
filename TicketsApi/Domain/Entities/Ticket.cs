namespace TicketsApi.Domain.Entities;

/// <summary>
/// Represents a support ticket
/// </summary>
public record Ticket
{
    public int TicketId { get; init; }
    public required int UserId { get; init; }
    public required string Subject { get; init; }
    public required string Description { get; init; }
    public bool IsClosed { get; init; } = false;
}
