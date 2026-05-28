using FluentAssertions;
using Tickets.Contexts.Orders.Domain.Entities;
using Tickets.Contexts.Orders.Domain.Enums;

namespace Tickets.Tests.Domain
{
    public class OrderTests
    {
        private readonly Guid _userId = Guid.NewGuid();
        private readonly Guid _eventId = Guid.NewGuid();

        [Fact]
        public void Constructor_ValidData_CreatesPendingOrder()
        {
            var tickets = new[] { new Ticket(_eventId, 50m), new Ticket(_eventId, 50m) };

            var order = new Order(_userId, _eventId, tickets);

            order.UserId.Should().Be(_userId);
            order.EventId.Should().Be(_eventId);
            order.Status.Should().Be(OrderStatus.Pending);
            order.Tickets.Should().HaveCount(2);
        }

        [Fact]
        public void Constructor_CalculatesTotalAmountCorrectly()
        {
            var tickets = new[] { new Ticket(_eventId, 50m), new Ticket(_eventId, 75m) };

            var order = new Order(_userId, _eventId, tickets);

            order.TotalAmount.Should().Be(125m);
        }

        [Fact]
        public void Confirm_ChangeStatusToConfirmed()
        {
            var tickets = new[] { new Ticket(_eventId, 50m) };
            var order = new Order(_userId, _eventId, tickets);

            order.Confirm();

            order.Status.Should().Be(OrderStatus.Confirmed);
        }
    }
}
