using FluentAssertions;
using Tickets.Contexts.Events.Domain.Entities;

namespace Tickets.Tests.Domain
{
    public class EventTests
    {
        [Fact]
        public void Constructor_FutureDate_CreatesEvent()
        {
            var futureDate = DateTime.UtcNow.AddDays(30);

            var ev = new Event("Show", "Descrição", futureDate);

            ev.Name.Should().Be("Show");
            ev.DateTime.Should().Be(futureDate);
        }

        [Fact]
        public void Constructor_PastDate_ThrowsArgumentException()
        {
            var pastDate = DateTime.UtcNow.AddDays(-1);

            Action act = () => new Event("Show", "Descrição", pastDate);

            act.Should().Throw<ArgumentException>()
                .WithMessage("*future*");
        }

        [Fact]
        public void AddTicketLot_AddsToCollection()
        {
            var ev = new Event("Show", "Descrição", DateTime.UtcNow.AddDays(30));
            var lot = new TicketLot(ev.Id, "Pista", 50m, 100);

            ev.AddTicketLot(lot);

            ev.TicketLots.Should().HaveCount(1);
        }
    }
}
