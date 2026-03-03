using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Mechanics.Commands.CreateMechanic
{
    public class CreateMechanicHandler : IRequestHandler<CreateMechanicCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITenantProvider _tenantProvider;

        public CreateMechanicHandler(
            IApplicationDbContext context,
            ITenantProvider tenantProvider)
        {
            _context = context;
            _tenantProvider = tenantProvider;
        }

        public async Task<Guid> Handle(CreateMechanicCommand request, CancellationToken cancellationToken)
        {
            var garageId = _tenantProvider.GetTenantGuid();

            var mechanic = new Mechanic(
                request.FirstName,
                request.LastName,
                request.NationalId!,
                request.PhoneNumber!,
                request.DOB,
                garageId);

            _context.Mechanics.Add(mechanic);

            await _context.SaveChangesAsync(cancellationToken);

            return mechanic.Id;
        }
    }
}