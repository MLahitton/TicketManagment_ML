using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateCabinConfigurationCommand(Guid Id, Guid AircraftId, Guid CabinTypeId, int SeatCount, bool IsActive) : IRequest<bool>;
