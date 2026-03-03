using MediatR;

public record CreateMechanicCommand(
    string FirstName,
    string LastName,
    string NationalId,
    string PhoneNumber,
    DateTime DOB
) : IRequest<Guid>;