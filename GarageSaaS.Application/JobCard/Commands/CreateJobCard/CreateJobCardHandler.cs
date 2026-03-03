using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.JobCards.Commands.CreateJobCard
{
    public class CreateJobCardHandler : IRequestHandler<CreateJobCardCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITenantProvider _tenantProvider;

        public CreateJobCardHandler(IApplicationDbContext context, ITenantProvider tenantProvider)
        {
            _context = context;
            _tenantProvider = tenantProvider;
        }

        public async Task<Guid> Handle(CreateJobCardCommand request, CancellationToken cancellationToken)
        {
            var garageId = _tenantProvider.GetTenantGuid();

            // These checks are tenant-safe because global query filters apply.
            var carExists = await _context.Cars.AnyAsync(x => x.Id == request.CarId, cancellationToken);
            if (!carExists) throw new Exception("Car not found for this garage.");

            var customerExists = await _context.Customers.AnyAsync(x => x.Id == request.CustomerId, cancellationToken);
            if (!customerExists) throw new Exception("Customer not found for this garage.");

            var mechanicExists = await _context.Mechanics.AnyAsync(x => x.Id == request.MechanicId, cancellationToken);
            if (!mechanicExists) throw new Exception("Mechanic not found for this garage.");

            var jobCard = new JobCard(
                request.CustomerId,
                request.CarId,
                request.MechanicId,
                request.Description,
                garageId);

            _context.JobCards.Add(jobCard);
            await _context.SaveChangesAsync(cancellationToken);

            return jobCard.Id;
        }
    }
}