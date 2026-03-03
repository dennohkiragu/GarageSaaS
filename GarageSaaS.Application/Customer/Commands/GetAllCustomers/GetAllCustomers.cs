using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Customers.Queries.GetAllCustomers
{
    public record GetAllCustomersQuery() : IRequest<List<Customer>>;
}