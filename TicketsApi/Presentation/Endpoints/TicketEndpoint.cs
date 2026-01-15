using FluentValidation;

namespace TicketsApi.Presentation.Endpoints;

public static class TicketEndpoints
{
    public static void MapTickets(this WebApplication app)
    {
        var ticketGroup = app.MapGroup("")
                             .WithTags("Tickets");

        ticketGroup.MapGet("tickets", GetTickets)
                   .WithName(nameof(GetTickets));

        ticketGroup.MapPost("createTicket", CreateTicket)
                   .WithName(nameof(CreateTicket));

        ticketGroup.MapPut("updateTicket/{ticketId}", UpdateTicket)
                   .WithName(nameof(UpdateTicket));
    }

    static IResult GetTickets(ITicketService ticketService)
    {
        var tickets = ticketService
            .GetTickets()
            .Select(t => t.ToResponse());

        return Results.Ok(tickets);
    }

    static IResult CreateTicket(
        CreateTicketRequest request,
        IValidator<CreateTicketRequest> validator,
        ITicketService ticketService)
    {
        var validation = validator.Validate(request);
        if (!validation.IsValid)
        {
            return Results.BadRequest(validation.Errors.Select(e => e.ErrorMessage));
        }

        var ticket = ticketService.CreateTicket(request);
        return Results.Created($"/tickets/{ticket.TicketId}", ticket.ToResponse());
    }

    static IResult UpdateTicket(int ticketId, ITicketService ticketService)
    {
        var success = ticketService.CloseTicket(ticketId);
        return success
            ? Results.NoContent()
            : Results.NotFound("Ticket not found");
    }
}
