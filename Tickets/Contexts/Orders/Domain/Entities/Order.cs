using Tickets.Contexts.Orders.Domain.Enums;

namespace Tickets.Contexts.Orders.Domain.Entities
{
    public class Order
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid EventId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<Ticket> _tickets = new();
        public IReadOnlyList<Ticket> Tickets => _tickets.AsReadOnly();

        protected Order() { }

        public Order(Guid userId, Guid eventId, IEnumerable<Ticket> tickets)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            EventId = eventId;
            CreatedAt = DateTime.UtcNow;
            Status = OrderStatus.Pending;

            foreach (var ticket in tickets)
            {
                ticket.SetOrderId(Id);
                _tickets.Add(ticket);
            }

            TotalAmount = _tickets.Sum(t => t.Price);
        }

        public void Confirm()
        {
            Status = OrderStatus.Confirmed;
        }
    }
}
