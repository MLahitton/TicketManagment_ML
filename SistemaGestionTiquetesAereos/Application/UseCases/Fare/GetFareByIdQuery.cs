using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetFareByIdQuery(Guid Id) : IRequest<Fare>;
