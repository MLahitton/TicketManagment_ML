using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePaymentMethodTypeCommand(string Name) : IRequest<Guid>;
