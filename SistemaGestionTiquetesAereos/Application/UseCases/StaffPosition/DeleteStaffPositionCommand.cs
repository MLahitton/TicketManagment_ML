using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteStaffPositionCommand(Guid Id) : IRequest<bool>;
