using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPaymentMethodTypeByIdQuery(Guid Id) : IRequest<PaymentMethodType>;
