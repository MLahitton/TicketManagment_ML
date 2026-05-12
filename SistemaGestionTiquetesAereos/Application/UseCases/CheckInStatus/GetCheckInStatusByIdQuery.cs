using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCheckInStatusByIdQuery(Guid Id) : IRequest<CheckInStatus>;
