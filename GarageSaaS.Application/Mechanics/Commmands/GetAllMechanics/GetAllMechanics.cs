using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.Mechanics.Queries.GetAllMechanics
{
    public record GetAllMechanicsQuery() : IRequest<List<Mechanic>>;
}