using System.Text.RegularExpressions;
using AirlineTicketSystem.Domain.Exceptions;
namespace AirlineTicketSystem.Domain.ValueObjects;
public sealed record IcaoCode
{
    private static readonly Regex Pattern = new(@"^[A-Z]{4}$", RegexOptions.Compiled);
    public string Value { get; }
    public IcaoCode(string value)
    {
        var normalized = value?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!Pattern.IsMatch(normalized))
        {
            throw new InvalidDomainStateException("ICAO code must contain exactly 4 letters.");
        }
        Value = normalized;
    }
    public override string ToString() => Value;
}