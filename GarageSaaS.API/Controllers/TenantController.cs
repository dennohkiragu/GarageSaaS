using GarageSaaS.Application.Tenants.Queries.GetTenantInfo;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GarageSaaS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TenantController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TenantController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tenant = await _mediator.Send(new GetTenantInfoQuery());
            return Ok(tenant);
        }
    }
}