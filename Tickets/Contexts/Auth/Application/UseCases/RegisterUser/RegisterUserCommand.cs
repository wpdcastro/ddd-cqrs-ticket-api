using MediatR;

namespace Tickets.Contexts.Auth.Application.UseCases.RegisterUser
{
    public class RegisterUserCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
