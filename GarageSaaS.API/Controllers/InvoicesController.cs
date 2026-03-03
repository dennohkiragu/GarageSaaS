using GarageSaaS.Application.Invoices.Commands.CreateInvoiceFromJobCard;
using GarageSaaS.Application.Invoices.Queries.GetAllInvoices;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GarageSaaS.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvoicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFromJobCard([FromBody] CreateInvoiceFromJobCardCommand command)
        {
            var invoiceId = await _mediator.Send(command);
            return Ok(new { InvoiceId = invoiceId });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _mediator.Send(new GetAllInvoicesQuery());
            return Ok(invoices);
        }
    }
}