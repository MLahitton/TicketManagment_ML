using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCheckInByIdQuery(Guid Id) : IRequest<CheckIn>;
