using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetStaffPositionByIdQuery(Guid Id) : IRequest<StaffPosition>;
