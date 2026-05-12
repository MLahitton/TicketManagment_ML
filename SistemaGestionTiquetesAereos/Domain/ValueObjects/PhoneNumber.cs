using System.Text.RegularExpressions;
using AirlineTicketSystem.Domain.Exceptions;
namespace AirlineTicketSystem.Domain.ValueObjects;
public sealed record PhoneNumber
{
    private static readonly Regex Pattern = new(@"^\+?[0-9]{7,20}$", RegexOptions.Compiled);
    public string Value { get; }
    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Pattern.IsMatch(value.Trim()))
        {
            throw new InvalidDomainStateException("Phone number format is invalid.");
        }
        Value = value.Trim();
    }
    public override string ToString() => Value;
}