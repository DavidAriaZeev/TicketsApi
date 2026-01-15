    namespace TicketsApi.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of ticket repository
/// </summary>
public class TicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public IReadOnlyList<Ticket> GetAll()
    {
        return _tickets;
    }

    public Ticket Add(Ticket ticket)
    {
        var ticketWithId = ticket with
        {
            TicketId = _nextId++
        };

        _tickets.Add(ticketWithId);
        return ticketWithId;
    }

    public bool Close(int ticketId)
    {
        var index = _tickets.FindIndex(t => t.TicketId == ticketId);
        if (index < 0)
        {
            return false;
        }

        var updated = _tickets[index] with
        {
            IsClosed = true
        };

        _tickets[index] = updated;
        return true;
    }
}
