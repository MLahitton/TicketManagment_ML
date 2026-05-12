using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPaymentStatusByIdQuery(Guid Id) : IRequest<PaymentStatus>;
