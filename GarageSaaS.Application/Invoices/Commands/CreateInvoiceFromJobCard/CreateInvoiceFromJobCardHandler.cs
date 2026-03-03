using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Invoices.Commands.CreateInvoiceFromJobCard
{
    public class CreateInvoiceFromJobCardHandler : IRequestHandler<CreateInvoiceFromJobCardCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITenantProvider _tenantProvider;

        public CreateInvoiceFromJobCardHandler(IApplicationDbContext context, ITenantProvider tenantProvider)
        {
            _context = context;
            _tenantProvider = tenantProvider;
        }

        public async Task<Guid> Handle(CreateInvoiceFromJobCardCommand request, CancellationToken cancellationToken)
        {
            var garageId = _tenantProvider.GetTenantGuid();

            // Tenant-safe: global query filters apply to JobCards
            var jobCard = await _context.JobCards
                .SingleOrDefaultAsync(j => j.Id == request.JobCardId, cancellationToken);

            if (jobCard is null)
                throw new Exception("JobCard not found for this garage.");

            // Invoice keeps it small: only parts + labour
            var invoice = new Invoice(
                jobCard.Id,
                jobCard.CustomerId,
                request.PartsCost,
                request.LaborCost,
                garageId);

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync(cancellationToken);

            return invoice.Id;
        }
    }
}