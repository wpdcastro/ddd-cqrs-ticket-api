namespace Tickets.Contexts.Orders.Application.Messaging
{
    public class OrderPlacedEvent
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
        public Guid EventId { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
