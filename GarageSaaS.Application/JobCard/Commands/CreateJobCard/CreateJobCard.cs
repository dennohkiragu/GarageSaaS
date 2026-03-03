using MediatR;

namespace GarageSaaS.Application.JobCards.Commands.CreateJobCard
{
    public record CreateJobCardCommand(
        Guid CustomerId,
        Guid CarId,
        Guid MechanicId,
        string Description
    ) : IRequest<Guid>;
}