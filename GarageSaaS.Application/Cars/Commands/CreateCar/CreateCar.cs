using MediatR;

namespace GarageSaaS.Application.Cars.Commands.CreateCar
{
    public record CreateCarCommand(
        string LicensePlate,
        string Model,
        Guid CustomerId
    ) : IRequest<Guid>;
}