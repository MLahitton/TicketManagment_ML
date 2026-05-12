using System.Text.RegularExpressions;
using AirlineTicketSystem.Domain.Exceptions;
namespace AirlineTicketSystem.Domain.ValueObjects;
public sealed record Email
{
    private static readonly Regex Pattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public string Value { get; }
    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Pattern.IsMatch(value))
        {
            throw new InvalidDomainStateException("Email format is invalid.");
        }
        Value = value.Trim().ToLowerInvariant();
    }
    public override string ToString() => Value;
}