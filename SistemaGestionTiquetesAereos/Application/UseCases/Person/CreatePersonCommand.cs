using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePersonCommand(string FirstName, string LastName, string DocumentNumber, Guid DocumentTypeId) : IRequest<Guid>;
