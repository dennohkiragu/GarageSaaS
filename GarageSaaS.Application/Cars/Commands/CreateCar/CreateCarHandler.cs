using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Cars.Commands.CreateCar
{
    public class CreateCarHandler : IRequestHandler<CreateCarCommand, Guid>
    {
        private readonly IApplicationDbContext _context;
        private readonly ITenantProvider _tenantProvider;

        public CreateCarHandler(IApplicationDbContext context, ITenantProvider tenantProvider)
        {
            _context = context;
            _tenantProvider = tenantProvider;
        }

        public async Task<Guid> Handle(CreateCarCommand request, CancellationToken cancellationToken)
        {
            var garageId = _tenantProvider.GetTenantGuid();

            var car = new Car(
                request.LicensePlate,
                request.Model,
                request.CustomerId,
                garageId);

            _context.Cars.Add(car);
            await _context.SaveChangesAsync(cancellationToken);

            return car.Id;
        }
    }
}