using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePersonPhoneCommand(Guid Id) : IRequest<bool>;
