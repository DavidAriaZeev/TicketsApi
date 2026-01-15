namespace TicketsApi.Application.Interfaces.Services;

/// <summary>
/// Application service for ticket operations
/// </summary>
public interface ITicketService
{
    IReadOnlyList<Ticket> GetTickets();

    Ticket CreateTicket(CreateTicketRequest request);

    bool CloseTicket(int ticketId);
}
