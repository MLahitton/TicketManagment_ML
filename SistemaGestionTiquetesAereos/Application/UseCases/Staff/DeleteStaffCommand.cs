using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record DeleteStaffCommand(Guid Id) : IRequest<bool>;
