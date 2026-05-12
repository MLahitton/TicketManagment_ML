using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPhoneCodeByIdQuery(Guid Id) : IRequest<PhoneCode>;
