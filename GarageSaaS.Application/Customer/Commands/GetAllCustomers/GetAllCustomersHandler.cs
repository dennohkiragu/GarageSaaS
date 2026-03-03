using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Customers.Queries.GetAllCustomers
{
    public class GetAllCustomersHandler : IRequestHandler<GetAllCustomersQuery, List<Customer>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllCustomersHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Customers.ToListAsync(cancellationToken);
        }
    }
}