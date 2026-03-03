using GarageSaaS.Application.JobCards.Commands.CreateJobCard;
using GarageSaaS.Application.JobCards.Queries.GetAllJobCards;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GarageSaaS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobCardsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobCardsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateJobCardCommand command)
        {
            var jobCardId = await _mediator.Send(command);
            return Ok(new { JobCardId = jobCardId });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobCards = await _mediator.Send(new GetAllJobCardsQuery());
            return Ok(jobCards);
        }
    }
}