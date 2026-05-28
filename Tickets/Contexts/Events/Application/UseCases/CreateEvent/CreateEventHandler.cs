using MediatR;
using Tickets.Contexts.Events.Domain.Entities;
using Tickets.Contexts.Events.Domain.Interfaces;

namespace Tickets.Contexts.Events.Application.UseCases.CreateEvent
{
    // IRequestHandler<TCommand, TResponse> = "eu processo CreateEventCommand e retorno Guid"
    public class CreateEventHandler : IRequestHandler<CreateEventCommand, Guid>
    {
        private readonly IEventRepository _repository;

        public CreateEventHandler(IEventRepository repository)
        {
            _repository = repository;
        }

        // Handle é o método que o MediatR chama quando alguém faz _mediator.Send(command)
        public async Task<Guid> Handle(CreateEventCommand command, CancellationToken cancellationToken)
        {
            var newEvent = new Event(command.Name, command.Description, command.DateTime);

            foreach (var lotCommand in command.TicketLots)
            {
                var lot = new TicketLot(newEvent.Id, lotCommand.Name, lotCommand.Price, lotCommand.TotalTickets);
                newEvent.AddTicketLot(lot);
            }

            await _repository.AddAsync(newEvent);
            await _repository.SaveChangesAsync();

            return newEvent.Id;
        }
    }
}
