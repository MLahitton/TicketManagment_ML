using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAvailabilityStatusByIdQuery(Guid Id) : IRequest<AvailabilityStatus>;
