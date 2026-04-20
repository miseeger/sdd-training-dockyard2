using Dockyard.Core.Projects;

namespace Dockyard.Web.Formatting;

public static class StatusText
{
    public static string For(ProjectStatus status) => status switch
    {
        ProjectStatus.Planned => "Geplant",
        ProjectStatus.Active => "Aktiv",
        ProjectStatus.Completed => "Abgeschlossen",
        ProjectStatus.Cancelled => "Storniert",
        _ => status.ToString(),
    };

    public static string CssClass(ProjectStatus status) => status switch
    {
        ProjectStatus.Planned => "text-bg-info",
        ProjectStatus.Active => "text-bg-success",
        ProjectStatus.Completed => "text-bg-secondary",
        ProjectStatus.Cancelled => "text-bg-warning",
        _ => "text-bg-light",
    };
}
