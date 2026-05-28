using MediatR;
using Tickets.Contexts.Auth.Application.Responses;

namespace Tickets.Contexts.Auth.Application.UseCases.Authenticate
{
    public class AuthenticateCommand : IRequest<AuthResponse>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
