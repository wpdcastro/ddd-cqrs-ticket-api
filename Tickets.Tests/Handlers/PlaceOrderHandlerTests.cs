using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using Moq;
using Tickets.Contexts.Events.Domain.Entities;
using Tickets.Contexts.Events.Domain.Interfaces;
using Tickets.Contexts.Orders.Application.Messaging;
using Tickets.Contexts.Orders.Application.UseCases.PlaceOrder;
using Tickets.Contexts.Orders.Domain.Enums;
using Tickets.Contexts.Orders.Domain.Interfaces;

namespace Tickets.Tests.Handlers
{
    public class PlaceOrderHandlerTests
    {
        private readonly Mock<IOrderRepository> _orderRepo = new();
        private readonly Mock<IEventRepository> _eventRepo = new();
        private readonly Mock<IPublishEndpoint> _publishEndpoint = new();
        private readonly Mock<ILogger<PlaceOrderHandler>> _logger = new();

        private PlaceOrderHandler CreateHandler() =>
            new(_orderRepo.Object, _eventRepo.Object, _publishEndpoint.Object, _logger.Object);

        [Fact]
        public async Task Handle_ValidCommand_CreatesOrderAndPublishesEvent()
        {
            var lot = new TicketLot(Guid.NewGuid(), "Pista", 50m, 100);
            var command = new PlaceOrderCommand
            {
                UserId = Guid.NewGuid(),
                TicketLotId = lot.Id,
                Quantity = 2
            };

            _eventRepo.Setup(r => r.GetTicketLotByIdAsync(lot.Id)).ReturnsAsync(lot);
            _publishEndpoint
                .Setup(p => p.Publish(It.IsAny<OrderPlacedEvent>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            var result = await CreateHandler().Handle(command, CancellationToken.None);

            result.Status.Should().Be(OrderStatus.Pending);
            result.TicketCount.Should().Be(2);
            result.TotalAmount.Should().Be(100m);

            _orderRepo.Verify(r => r.AddAsync(It.IsAny<Tickets.Contexts.Orders.Domain.Entities.Order>()), Times.Once);
            _orderRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
            _publishEndpoint.Verify(p => p.Publish(It.IsAny<OrderPlacedEvent>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_TicketLotNotFound_ThrowsInvalidOperationException()
        {
            var command = new PlaceOrderCommand
            {
                UserId = Guid.NewGuid(),
                TicketLotId = Guid.NewGuid(),
                Quantity = 1
            };

            _eventRepo.Setup(r => r.GetTicketLotByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TicketLot?)null);

            Func<Task> act = () => CreateHandler().Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Ticket lot not found*");
        }

        [Fact]
        public async Task Handle_NotEnoughTickets_ThrowsInvalidOperationException()
        {
            var lot = new TicketLot(Guid.NewGuid(), "Pista", 50m, 1);
            var command = new PlaceOrderCommand
            {
                UserId = Guid.NewGuid(),
                TicketLotId = lot.Id,
                Quantity = 5
            };

            _eventRepo.Setup(r => r.GetTicketLotByIdAsync(lot.Id)).ReturnsAsync(lot);

            Func<Task> act = () => CreateHandler().Handle(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*Available: 1*");
        }
    }
}
