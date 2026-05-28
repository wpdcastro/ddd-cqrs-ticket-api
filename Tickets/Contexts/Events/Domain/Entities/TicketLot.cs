namespace Tickets.Contexts.Events.Domain.Entities
{
    public class TicketLot
    {
        public Guid Id { get; private set; }
        public Guid EventId { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int TotalTickets { get; private set; }
        public int AvailableTickets { get; private set; }
        public DateTime CreatedAt { get; private set; }

        protected TicketLot() { Name = null!; }

        public TicketLot(Guid eventId, string name, decimal price, int totalTickets)
        {
            if (totalTickets <= 0)
                throw new ArgumentException("Total tickets must be greater than zero.");

            Id = Guid.NewGuid();
            EventId = eventId;
            Name = name;
            Price = price;
            TotalTickets = totalTickets;
            AvailableTickets = totalTickets;
            CreatedAt = DateTime.UtcNow;
        }

        public void Decrement(int quantity)
        {
            if (quantity > AvailableTickets)
                throw new InvalidOperationException(
                    $"Not enough tickets. Available: {AvailableTickets}, requested: {quantity}.");

            AvailableTickets -= quantity;
        }
    }
}
