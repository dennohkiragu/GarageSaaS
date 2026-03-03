using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Cars.Queries.GetAllCars
{
    public class GetAllCarsHandler : IRequestHandler<GetAllCarsQuery, List<Car>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllCarsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Car>> Handle(GetAllCarsQuery request, CancellationToken cancellationToken)
        {
            return await _context.Cars.ToListAsync(cancellationToken);
        }
    }
}