using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePaymentMethodCommand(Guid Id, Guid ClientId, Guid PaymentMethodTypeId, Guid? CardIssuerId, Guid? CardTypeId, string LastFour, bool IsActive) : IRequest<bool>;
