using GarageSaaS.Domain.Entities;
using MediatR;

namespace GarageSaaS.Application.JobCards.Queries.GetAllJobCards
{
    public record GetAllJobCardsQuery() : IRequest<List<JobCard>>;
}