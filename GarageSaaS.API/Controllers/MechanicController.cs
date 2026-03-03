using GarageSaaS.Application.Mechanics.Commands.CreateMechanic;
using GarageSaaS.Application.Mechanics.Queries.GetAllMechanics;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GarageSaaS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MechanicsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MechanicsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMechanicCommand command)
        {
            var mechanicId = await _mediator.Send(command);
            return Ok(new { MechanicId = mechanicId });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var mechanics = await _mediator.Send(new GetAllMechanicsQuery());
            return Ok(mechanics);
        }
    }
}