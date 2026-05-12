using AirlineTicketSystem.Domain.Entities;
using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record GetEmailDomainByIdQuery(Guid Id) : IRequest<EmailDomain>;
