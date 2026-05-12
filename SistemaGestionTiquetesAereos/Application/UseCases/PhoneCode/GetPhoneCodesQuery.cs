using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetPhoneCodesQuery : IRequest<IReadOnlyList<PhoneCode>>;
