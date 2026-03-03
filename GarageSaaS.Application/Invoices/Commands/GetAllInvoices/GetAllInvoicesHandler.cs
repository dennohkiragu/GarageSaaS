using GarageSaaS.Application.Common.Interfaces;
using GarageSaaS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace GarageSaaS.Application.Invoices.Queries.GetAllInvoices
{
    public class GetAllInvoicesHandler : IRequestHandler<GetAllInvoicesQuery, List<Invoice>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllInvoicesHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Invoices.ToListAsync(cancellationToken);
        }
    }
}