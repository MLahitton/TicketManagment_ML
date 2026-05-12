using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreateStaffPositionCommand(string Name) : IRequest<Guid>;
