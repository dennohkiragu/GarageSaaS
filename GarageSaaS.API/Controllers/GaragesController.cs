using GarageSaaS.Application.Garages.Commands.CreateGarage;
using GarageSaaS.Application.Garages.Queries.GetAllGarages;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GarageSaaS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GaragesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public GaragesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateGarageCommand command)
        {
            var garageId = await _mediator.Send(command);
            return Ok(new { GarageId = garageId });
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var garages = await _mediator.Send(new GetAllGaragesQuery());
            return Ok(garages);
        }
    }
}