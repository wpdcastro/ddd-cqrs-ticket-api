namespace Tickets.Contexts.Events.Application.Responses
{
    public class EventResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DateTime { get; set; }
        public List<TicketLotResponse> TicketLots { get; set; } = new();
    }

    public class TicketLotResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int AvailableTickets { get; set; }
        public int TotalTickets { get; set; }
    }
}
