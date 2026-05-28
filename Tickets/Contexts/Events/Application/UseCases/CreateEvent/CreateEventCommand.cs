using MediatR;
using Tickets.Contexts.Events.Application.Requests;

namespace Tickets.Contexts.Events.Application.UseCases.CreateEvent
{
    // IRequest<Guid> = "quem processar esse command deve retornar um Guid"
    public class CreateEventCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DateTime { get; set; }
        public List<CreateTicketLotRequest> TicketLots { get; set; } = new();
    }
}
