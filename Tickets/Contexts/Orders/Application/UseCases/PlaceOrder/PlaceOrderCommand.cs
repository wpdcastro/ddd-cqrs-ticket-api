using MediatR;
using Tickets.Contexts.Orders.Application.Responses;

namespace Tickets.Contexts.Orders.Application.UseCases.PlaceOrder
{
    // "PlaceOrder" é o nome de domínio — mais expressivo que "CreateOrder"
    public class PlaceOrderCommand : IRequest<OrderResponse>
    {
        public Guid UserId { get; set; }
        public Guid TicketLotId { get; set; }
        public int Quantity { get; set; }
    }
}
