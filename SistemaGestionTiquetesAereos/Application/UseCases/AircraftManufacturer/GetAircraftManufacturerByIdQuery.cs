using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetAircraftManufacturerByIdQuery(Guid Id) : IRequest<AircraftManufacturer>;
