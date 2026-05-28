namespace Tickets.Contexts.Events.Domain.Entities
{
    public class Event
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public DateTime DateTime { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<TicketLot> _ticketLots = new();
        public IReadOnlyList<TicketLot> TicketLots => _ticketLots.AsReadOnly();

        protected Event()
        {
            Name = null!;
            Description = null!;
        }

        public Event(string name, string description, DateTime dateTime)
        {
            if (dateTime <= System.DateTime.UtcNow)
                throw new ArgumentException("Event date must be in the future.");

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            DateTime = dateTime;
            CreatedAt = System.DateTime.UtcNow;
        }

        public void AddTicketLot(TicketLot lot) => _ticketLots.Add(lot);
    }
}
