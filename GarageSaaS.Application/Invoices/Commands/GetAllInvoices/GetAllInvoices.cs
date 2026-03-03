using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Invoices.Queries.GetAllInvoices
{
    public record GetAllInvoicesQuery() : IRequest<List<Invoice>>;
}