using Tickets.Contexts.Orders.Domain.Enums;

namespace Tickets.Contexts.Orders.Application.Responses
{
    public class OrderResponse
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid EventId { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public int TicketCount { get; set; }
    }
}
