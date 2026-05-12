using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeletePhoneCodeCommand(Guid Id) : IRequest<bool>;
