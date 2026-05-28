using Tickets.Contexts.Auth.Domain.Entities;

namespace Tickets.Contexts.Auth.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task<User?> GetByEmailAsync(string email);
        Task SaveChangesAsync();
    }
}
