using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetSeatLocationTypeByIdQuery(Guid Id) : IRequest<SeatLocationType>;
