using Tickets.Contexts.Events.Domain.Entities;
using Tickets.Shared.Pagination;

namespace Tickets.Contexts.Events.Domain.Interfaces
{
    public interface IEventRepository
    {
        Task AddAsync(Event newEvent);
        Task<Paginate<Event>> GetPagedAsync(int page, int pageSize);
        Task<TicketLot?> GetTicketLotByIdAsync(Guid ticketLotId);
        Task SaveChangesAsync();
    }
}
