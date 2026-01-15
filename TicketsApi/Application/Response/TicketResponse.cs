namespace TicketsApi.Application.Response;

public record TicketResponse
{
    public required int TicketId { get; init; }
    public required int UserId { get; init; }
    public required string Subject { get; init; }
    public required string Description { get; init; }
    public required bool IsClosed { get; init; }
}
