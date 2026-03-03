using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Cars.Queries.GetAllCars
{
    public class GetAllCarsQuery : IRequest<List<Car>>
    {
    }
}