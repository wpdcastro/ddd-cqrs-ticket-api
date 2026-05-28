using FluentAssertions;
using Tickets.Contexts.Events.Domain.Entities;

namespace Tickets.Tests.Domain
{
    public class TicketLotTests
    {
        private readonly Guid _eventId = Guid.NewGuid();

        [Fact]
        public void Constructor_ValidData_CreatesLotCorrectly()
        {
            var lot = new TicketLot(_eventId, "Pista", 50m, 100);

            lot.EventId.Should().Be(_eventId);
            lot.Name.Should().Be("Pista");
            lot.Price.Should().Be(50m);
            lot.TotalTickets.Should().Be(100);
            lot.AvailableTickets.Should().Be(100);
        }

        [Fact]
        public void Constructor_ZeroTickets_ThrowsArgumentException()
        {
            Action act = () => new TicketLot(_eventId, "Pista", 50m, 0);

            act.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void Decrement_ValidQuantity_ReducesAvailableTickets()
        {
            var lot = new TicketLot(_eventId, "Pista", 50m, 100);

            lot.Decrement(10);

            lot.AvailableTickets.Should().Be(90);
        }

        [Fact]
        public void Decrement_MoreThanAvailable_ThrowsInvalidOperationException()
        {
            var lot = new TicketLot(_eventId, "Pista", 50m, 5);

            Action act = () => lot.Decrement(10);

            act.Should().Throw<InvalidOperationException>()
                .WithMessage("*Available: 5*");
        }
    }
}
