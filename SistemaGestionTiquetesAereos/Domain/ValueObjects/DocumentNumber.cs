using System.Text.RegularExpressions;
using AirlineTicketSystem.Domain.Exceptions;
namespace AirlineTicketSystem.Domain.ValueObjects;
public sealed record DocumentNumber
{
    private static readonly Regex Pattern = new(@"^[A-Za-z0-9\-]{5,20}$", RegexOptions.Compiled);
    public string Value { get; }
    public DocumentNumber(string value)
    {
        var normalized = value?.Trim() ?? string.Empty;
        if (!Pattern.IsMatch(normalized))
        {
            throw new InvalidDomainStateException("Document number format is invalid.");
        }
        Value = normalized;
    }
    public override string ToString() => Value;
}