using BCrypt.Net;
using MediatR;
using Tickets.Contexts.Auth.Domain.Entities;
using Tickets.Contexts.Auth.Domain.Interfaces;

namespace Tickets.Contexts.Auth.Application.UseCases.RegisterUser
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, Guid>
    {
        private readonly IUserRepository _repository;

        public RegisterUserHandler(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);
            var user = new User(command.Name, command.Email, passwordHash);

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return user.Id;
        }
    }
}
