namespace Tickets.Contexts.Orders.Domain.Entities
{
    public class Ticket
    {
        public Guid Id { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid EventId { get; private set; }
        public decimal Price { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected Ticket() { }

        public Ticket(Guid eventId, decimal price)
        {
            Id = Guid.NewGuid();
            EventId = eventId;
            Price = price;
            CreatedAt = DateTime.UtcNow;
        }

        internal void SetOrderId(Guid orderId) => OrderId = orderId;
    }
}
