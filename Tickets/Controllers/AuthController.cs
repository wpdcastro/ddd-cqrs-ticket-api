using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tickets.Contexts.Auth.Application.UseCases.Authenticate;
using Tickets.Contexts.Auth.Application.UseCases.RegisterUser;

namespace Tickets.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterUserCommand command)
        {
            var id = await _mediator.Send(command);
            return Created(string.Empty, new { id });
        }

        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate(AuthenticateCommand command)
        {
            var response = await _mediator.Send(command);
            return Ok(response);
        }
    }
}
