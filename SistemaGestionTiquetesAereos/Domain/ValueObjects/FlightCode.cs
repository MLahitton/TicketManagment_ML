using System.Text.RegularExpressions;
using AirlineTicketSystem.Domain.Exceptions;
namespace AirlineTicketSystem.Domain.ValueObjects;
public sealed record FlightCode
{
    private static readonly Regex Pattern = new(@"^[A-Z]{2}[0-9]{1,4}$", RegexOptions.Compiled);
    public string Value { get; }
    public FlightCode(string value)
    {
        var normalized = value?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!Pattern.IsMatch(normalized))
        {
            throw new InvalidDomainStateException("Flight code must have airline prefix + numeric value (e.g. AV1234).");
        }
        Value = normalized;
    }
    public override string ToString() => Value;
}