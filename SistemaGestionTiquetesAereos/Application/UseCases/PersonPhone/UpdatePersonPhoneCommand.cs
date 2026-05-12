using MediatR;

namespace AirlineTicketSystem.Application.UseCases;

public sealed record UpdatePersonPhoneCommand(Guid Id, string Number, Guid PersonId, Guid PhoneCodeId, bool IsActive) : IRequest<bool>;
