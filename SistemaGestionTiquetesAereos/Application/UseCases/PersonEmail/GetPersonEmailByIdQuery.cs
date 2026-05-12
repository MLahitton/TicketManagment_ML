using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPersonEmailByIdQuery(Guid Id) : IRequest<PersonEmail>;
