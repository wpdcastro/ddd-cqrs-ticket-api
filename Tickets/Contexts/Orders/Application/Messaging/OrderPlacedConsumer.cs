using MassTransit;
using Tickets.Contexts.Orders.Domain.Interfaces;

namespace Tickets.Contexts.Orders.Application.Messaging
{
    public class OrderPlacedConsumer : IConsumer<OrderPlacedEvent>
    {
        private readonly IOrderRepository _repository;
        private readonly ILogger<OrderPlacedConsumer> _logger;

        public OrderPlacedConsumer(IOrderRepository repository, ILogger<OrderPlacedConsumer> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
        {
            var order = await _repository.GetByIdAsync(context.Message.OrderId)
                ?? throw new InvalidOperationException($"Order {context.Message.OrderId} not found.");

            order.Confirm();

            await _repository.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} confirmed", order.Id);
        }
    }
}
