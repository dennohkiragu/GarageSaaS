using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Mechanics.Queries.GetAllMechanics
{
    public class GetAllMechanicsHandler 
        : IRequestHandler<GetAllMechanicsQuery, List<Mechanic>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllMechanicsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Mechanic>> Handle(
            GetAllMechanicsQuery request,
            CancellationToken cancellationToken)
        {
            // Tenant filtering happens automatically via Global Query Filter
            return await _context.Mechanics
                .ToListAsync(cancellationToken);
        }
    }
}