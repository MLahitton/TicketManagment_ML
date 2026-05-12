using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPaymentMethodByIdQuery(Guid Id) : IRequest<PaymentMethod>;
