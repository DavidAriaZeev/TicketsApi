namespace TicketsApi.Application.Services;

/// <summary>
/// Ticket application service
/// </summary>
public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public IReadOnlyList<Ticket> GetTickets()
    {
        return _ticketRepository.GetAll();
    }

    public Ticket CreateTicket(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            UserId = request.UserId,
            Subject = request.Subject,
            Description = request.Description,
            IsClosed = false
        };

        return _ticketRepository.Add(ticket);
    }

    public bool CloseTicket(int ticketId)
    {
        return _ticketRepository.Close(ticketId);
    }
}
