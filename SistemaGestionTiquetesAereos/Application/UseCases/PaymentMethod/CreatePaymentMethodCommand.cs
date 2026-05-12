using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePaymentMethodCommand(Guid ClientId, Guid PaymentMethodTypeId, Guid? CardIssuerId, Guid? CardTypeId, string LastFour) : IRequest<Guid>;
