using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPersonByIdQuery(Guid Id) : IRequest<Person>;
