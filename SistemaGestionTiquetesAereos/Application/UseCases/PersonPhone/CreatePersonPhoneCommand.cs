using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record CreatePersonPhoneCommand(string Number, Guid PersonId, Guid PhoneCodeId) : IRequest<Guid>;
