using MediatR;

namespace GarageSaaS.Application.Invoices.Commands.CreateInvoiceFromJobCard
{
    public record CreateInvoiceFromJobCardCommand(
        Guid JobCardId,
        decimal PartsCost,
        decimal LaborCost
    ) : IRequest<Guid>;
}