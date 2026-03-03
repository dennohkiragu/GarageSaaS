using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Garages.Commands.CreateGarage
{
    public class CreateGarageHandler : IRequestHandler<CreateGarage, Guid>
    {
        private readonly IGarageRepository _garageRepository;

        public CreateGarageHandler(IGarageRepository garageRepository)
        {
            _garageRepository = garageRepository;
        }

        public async Task<Guid> Handle(CreateGarage request, CancellationToken cancellationToken)
        {
            var exists = await _garageRepository.SubdomainExistsAsync(request.Subdomain, cancellationToken);

            if (exists)
                throw new Exception("Subdomain already taken");

            var garage = new Garage(request.Name, request.Subdomain, request.LogoUrl, request.BackgroundImageUrl);

            await _garageRepository.AddAsync(garage, cancellationToken);

            return garage.Id;
        }
    }
}