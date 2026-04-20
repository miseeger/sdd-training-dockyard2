namespace Dockyard.Core.Projects;

/// <summary>
/// Gespeicherter Status eines Projekts (seit Version 1.2.0).
/// Übergänge: Planned → Active → Completed; Planned oder Active → Cancelled.
/// </summary>
public enum ProjectStatus
{
    Planned = 0,
    Active = 1,
    Completed = 2,
    Cancelled = 3,
}
