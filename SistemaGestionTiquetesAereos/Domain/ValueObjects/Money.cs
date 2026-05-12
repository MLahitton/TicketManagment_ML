using AirlineTicketSystem.Domain.Exceptions;
namespace AirlineTicketSystem.Domain.ValueObjects;
public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }
    public Money(decimal amount, string currency)
    {
        if (amount < 0)
        {
            throw new InvalidDomainStateException("Amount cannot be negative.");
        }
        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length is < 3 or > 3)
        {
            throw new InvalidDomainStateException("Currency must be a 3-character ISO code.");
        }
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
    }
}