using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPersonPhoneByIdQuery(Guid Id) : IRequest<PersonPhone>;
