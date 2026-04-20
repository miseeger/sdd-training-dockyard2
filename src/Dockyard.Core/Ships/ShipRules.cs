using System.Text.RegularExpressions;

namespace Dockyard.Core.Ships;

public static partial class ShipRules
{
    public const int MaxNameLength = 80;

    /// <summary>Liefert alle Verstöße gegen die Regeln für Schiffsstammdaten.</summary>
    public static IReadOnlyList<string> Validate(string? code, string? name)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(code) || !CodePattern().IsMatch(code))
        {
            errors.Add("Das Kürzel besteht aus genau drei Großbuchstaben oder Ziffern.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            errors.Add("Der Name des Schiffs fehlt.");
        }
        else if (name.Length > MaxNameLength)
        {
            errors.Add($"Der Name darf höchstens {MaxNameLength} Zeichen lang sein.");
        }

        return errors;
    }

    internal static void EnsureValid(string? code, string? name)
    {
        var errors = Validate(code, name);
        if (errors.Count > 0)
        {
            throw new DomainRuleException(errors[0]);
        }
    }

    [GeneratedRegex("^[A-Z0-9]{3}$")]
    private static partial Regex CodePattern();
}
