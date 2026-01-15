namespace TicketsApi.Domain.Interfaces;

/// <summary>
/// Contract for ticket persistence
/// </summary>
public interface ITicketRepository
{
    IReadOnlyList<Ticket> GetAll();

    Ticket Add(Ticket ticket);

    bool Close(int ticketId);
}
