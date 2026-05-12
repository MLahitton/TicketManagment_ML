using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetCardIssuerByIdQuery(Guid Id) : IRequest<CardIssuer>;
