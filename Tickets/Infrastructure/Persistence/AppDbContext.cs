using Microsoft.EntityFrameworkCore;
using Tickets.Contexts.Auth.Domain.Entities;
using Tickets.Contexts.Events.Domain.Entities;
using Tickets.Contexts.Orders.Domain.Entities;

namespace Tickets.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TicketLot>().Property(t => t.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Ticket>().Property(t => t.Price).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
        }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<TicketLot> TicketLots => Set<TicketLot>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<Ticket> Tickets => Set<Ticket>();
    }
}
