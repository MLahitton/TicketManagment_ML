using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePaymentMethodTypeCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
