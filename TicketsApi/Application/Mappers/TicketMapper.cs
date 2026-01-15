namespace TicketsApi.Application.Mappers;

public static class TicketMapper
{
    public static TicketResponse ToResponse(this Ticket ticket)
        => new()
        {
            TicketId = ticket.TicketId,
            UserId = ticket.UserId,
            Subject = ticket.Subject,
            Description = ticket.Description,
            IsClosed = ticket.IsClosed
        };
}
