using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPaymentStatusesQuery : IRequest<IReadOnlyList<PaymentStatus>>;
