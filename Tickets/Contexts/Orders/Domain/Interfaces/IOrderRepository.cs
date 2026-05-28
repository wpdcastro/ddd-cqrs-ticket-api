using Tickets.Contexts.Orders.Domain.Entities;

namespace Tickets.Contexts.Orders.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetByIdAsync(Guid id);
        Task SaveChangesAsync();
    }
}
