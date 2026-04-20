namespace Dockyard.Core;

/// <summary>
/// Eine Fachregel wurde verletzt. Die Nachricht ist für Anwender:innen formuliert
/// und wird in der Oberfläche unverändert angezeigt.
/// </summary>
public sealed class DomainRuleException : Exception
{
    public DomainRuleException(string message)
        : base(message)
    {
    }

    public DomainRuleException()
    {
    }

    public DomainRuleException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
