using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdateStaffPositionCommand(Guid Id, string Name, bool IsActive) : IRequest<bool>;
