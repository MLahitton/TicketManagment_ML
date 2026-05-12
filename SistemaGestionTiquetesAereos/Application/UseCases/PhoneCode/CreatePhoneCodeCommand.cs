using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePhoneCodeCommand(string Code) : IRequest<Guid>;
