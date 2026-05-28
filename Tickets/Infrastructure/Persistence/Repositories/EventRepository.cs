using Microsoft.EntityFrameworkCore;
using Tickets.Contexts.Events.Domain.Entities;
using Tickets.Contexts.Events.Domain.Interfaces;
using Tickets.Shared.Pagination;

namespace Tickets.Infrastructure.Persistence.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _context;

        public EventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Event newEvent)
        {
            await _context.Events.AddAsync(newEvent);
        }

        public async Task<Paginate<Event>> GetPagedAsync(int page, int pageSize)
        {
            var totalCount = await _context.Events.CountAsync();

            var items = await _context.Events
                .OrderBy(e => e.DateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new Paginate<Event>(items, page, pageSize, totalCount);
        }

        public async Task<TicketLot?> GetTicketLotByIdAsync(Guid ticketLotId)
        {
            return await _context.TicketLots.FindAsync(ticketLotId);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
