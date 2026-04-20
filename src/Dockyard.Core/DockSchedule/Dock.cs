namespace Dockyard.Core.DockSchedule;

/// <summary>Ein Liegeplatz der Werft (Dock 1 bis Dock 4). Stammdaten, gepflegt über Migrationen.</summary>
public class Dock
{
    private Dock()
    {
        // für EF Core
    }

    public Dock(int id, string name, int sortOrder)
    {
        Id = id;
        Name = name;
        SortOrder = sortOrder;
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public int SortOrder { get; private set; }
}
