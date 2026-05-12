using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPassengerTypeByIdQuery(Guid Id) : IRequest<PassengerType>;
