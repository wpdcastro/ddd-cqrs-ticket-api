using MassTransit;
using MediatR;
using Tickets.Contexts.Events.Domain.Interfaces;
using Tickets.Contexts.Orders.Application.Messaging;
using Tickets.Contexts.Orders.Application.Responses;
using Tickets.Contexts.Orders.Domain.Entities;
using Tickets.Contexts.Orders.Domain.Interfaces;

namespace Tickets.Contexts.Orders.Application.UseCases.PlaceOrder
{
    public class PlaceOrderHandler : IRequestHandler<PlaceOrderCommand, OrderResponse>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IEventRepository _eventRepository;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<PlaceOrderHandler> _logger;

        public PlaceOrderHandler(IOrderRepository orderRepository, IEventRepository eventRepository, IPublishEndpoint publishEndpoint, ILogger<PlaceOrderHandler> logger)
        {
            _orderRepository = orderRepository;
            _eventRepository = eventRepository;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task<OrderResponse> Handle(PlaceOrderCommand command, CancellationToken cancellationToken)
        {
            var lot = await _eventRepository.GetTicketLotByIdAsync(command.TicketLotId)
                ?? throw new InvalidOperationException("Ticket lot not found.");

            lot.Decrement(command.Quantity);

            var tickets = Enumerable.Range(0, command.Quantity)
                .Select(_ => new Ticket(lot.EventId, lot.Price));

            var order = new Order(command.UserId, lot.EventId, tickets);

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} placed for user {UserId}, total {TotalAmount}", order.Id, order.UserId, order.TotalAmount);

            await _publishEndpoint.Publish(new OrderPlacedEvent
            {
                OrderId = order.Id,
                UserId = order.UserId,
                EventId = order.EventId,
                TotalAmount = order.TotalAmount
            }, cancellationToken);

            return new OrderResponse
            {
                Id = order.Id,
                UserId = order.UserId,
                EventId = order.EventId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                TicketCount = order.Tickets.Count
            };
        }
    }
}
