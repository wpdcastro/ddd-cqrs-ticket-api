namespace Tickets.Contexts.Events.Application.Requests
{
    public class CreateTicketLotRequest
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int TotalTickets { get; set; }
    }
}
