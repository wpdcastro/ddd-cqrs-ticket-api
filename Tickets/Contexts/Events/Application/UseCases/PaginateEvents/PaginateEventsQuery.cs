using MediatR;
using Tickets.Contexts.Events.Application.Responses;
using Tickets.Shared.Pagination;

namespace Tickets.Contexts.Events.Application.UseCases.PaginateEvents
{
    // Query = operação de leitura. Retorna dados, não modifica estado.
    public class PaginateEventsQuery : IRequest<Paginate<EventResponse>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
