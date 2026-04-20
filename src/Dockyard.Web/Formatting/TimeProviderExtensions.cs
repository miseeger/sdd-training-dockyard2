namespace Dockyard.Web.Formatting;

public static class TimeProviderExtensions
{
    /// <summary>Das heutige Datum in der lokalen Zeit des Servers.</summary>
    public static DateOnly Today(this TimeProvider timeProvider) =>
        DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);
}
