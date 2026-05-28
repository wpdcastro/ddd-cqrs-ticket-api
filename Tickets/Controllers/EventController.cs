using MediatR;
using Microsoft.AspNetCore.Mvc;
using Tickets.Contexts.Events.Application.UseCases.CreateEvent;
using Tickets.Contexts.Events.Application.UseCases.PaginateEvents;

namespace Tickets.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IMediator _mediator;

        public EventController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateEventCommand command)
        {
            var id = await _mediator.Send(command);
            return Created(string.Empty, new { id });
        }

        [HttpGet]
        public async Task<IActionResult> Paginate([FromQuery] PaginateEventsQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
