using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePhoneCodeCommand(Guid Id, string Code, bool IsActive) : IRequest<bool>;
