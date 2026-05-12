using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPaymentMethodTypesQuery : IRequest<IReadOnlyList<PaymentMethodType>>;
