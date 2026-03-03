using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.JobCards.Queries.GetAllJobCards
{
    public class GetAllJobCardsHandler : IRequestHandler<GetAllJobCardsQuery, List<JobCard>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllJobCardsHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<JobCard>> Handle(GetAllJobCardsQuery request, CancellationToken cancellationToken)
        {
            return await _context.JobCards.ToListAsync(cancellationToken);
        }
    }
}