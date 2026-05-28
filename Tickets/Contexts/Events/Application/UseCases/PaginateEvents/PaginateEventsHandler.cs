using MediatR;
using Tickets.Contexts.Events.Application.Responses;
using Tickets.Contexts.Events.Domain.Interfaces;
using Tickets.Shared.Pagination;

namespace Tickets.Contexts.Events.Application.UseCases.PaginateEvents
{
    public class PaginateEventsHandler : IRequestHandler<PaginateEventsQuery, Paginate<EventResponse>>
    {
        private readonly IEventRepository _repository;

        public PaginateEventsHandler(IEventRepository repository)
        {
            _repository = repository;
        }

        public async Task<Paginate<EventResponse>> Handle(PaginateEventsQuery query, CancellationToken cancellationToken)
        {
            var paged = await _repository.GetPagedAsync(query.Page, query.PageSize);

            var items = paged.Items
                .Select(e => new EventResponse
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description,
                    DateTime = e.DateTime,
                    TicketLots = e.TicketLots.Select(l => new TicketLotResponse
                    {
                        Id = l.Id,
                        Name = l.Name,
                        Price = l.Price,
                        AvailableTickets = l.AvailableTickets,
                        TotalTickets = l.TotalTickets
                    }).ToList()
                })
                .ToList();

            return new Paginate<EventResponse>(items, paged.Page, paged.PageSize, paged.TotalCount);
        }
    }
}
