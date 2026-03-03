using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;

using GarageSaaS.Application.Garages.Queries.GetAllGarages;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Garages.Commands.GetAllGarages
{
    public class GetAllGaragesHandler 
        : IRequestHandler<GetAllGaragesQuery, List<Garage>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllGaragesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Garage>> Handle(
            GetAllGaragesQuery request,
            CancellationToken cancellationToken)
        {
            return await _context.Garages
                .ToListAsync(cancellationToken);
        }
    }
}