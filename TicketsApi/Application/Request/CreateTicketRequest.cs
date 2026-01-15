namespace TicketsApi.Application.Request;

/// <summary>
/// Request model for creating a new ticket
/// </summary>
public record CreateTicketRequest
{
    public required int UserId { get; init; }

    public required string Subject { get; init; }

    public required string Description { get; init; }
}
