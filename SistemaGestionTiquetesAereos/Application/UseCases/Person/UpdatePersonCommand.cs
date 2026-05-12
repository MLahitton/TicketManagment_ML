using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePersonCommand(Guid Id, string FirstName, string LastName, string DocumentNumber, Guid DocumentTypeId, bool IsActive) : IRequest<bool>;
