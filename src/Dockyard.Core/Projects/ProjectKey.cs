using System.Globalization;
using System.Text.RegularExpressions;

namespace Dockyard.Core.Projects;

/// <summary>
/// Projektschlüssel nach dem Schema <c>&lt;Kunde&gt;-&lt;Schiff&gt;-&lt;Nr&gt;</c>, z. B. <c>HFL-PER-02</c>.
/// Die Nummer läuft je Schiff und ist zweistellig.
/// </summary>
public readonly partial record struct ProjectKey
{
    public const int MaxNumber = 99;

    private ProjectKey(string value) => Value = value;

    public string Value { get; }

    public static ProjectKey Create(string customerCode, string shipCode, int number)
    {
        if (number is < 1 or > MaxNumber)
        {
            throw new DomainRuleException("Für dieses Schiff sind keine Projektnummern mehr frei.");
        }

        return Parse($"{customerCode}-{shipCode}-{number.ToString("00", CultureInfo.InvariantCulture)}");
    }

    public static ProjectKey Parse(string value)
    {
        if (!KeyPattern().IsMatch(value))
        {
            throw new DomainRuleException($"„{value}“ ist kein gültiger Projektschlüssel.");
        }

        return new ProjectKey(value);
    }

    /// <summary>Nächste freie Nummer für ein Schiff, ausgehend von den vorhandenen Schlüsseln dieses Schiffs.</summary>
    public static int NextNumber(IEnumerable<string> existingKeysOfShip)
    {
        var highest = existingKeysOfShip
            .Select(key => int.Parse(key[^2..], CultureInfo.InvariantCulture))
            .DefaultIfEmpty(0)
            .Max();
        return highest + 1;
    }

    public override string ToString() => Value;

    [GeneratedRegex("^[A-Z0-9]{3}-[A-Z0-9]{3}-[0-9]{2}$")]
    private static partial Regex KeyPattern();
}
