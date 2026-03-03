using MediatR;

namespace GarageSaaS.Application.Cars.Commands.CreateCar
{
    public class CreateCarCommand : IRequest<Guid>
    {
        public string LicensePlate { get; set; }
        public string Model { get; set; }
        public Guid CustomerId { get; set; }
    }
}