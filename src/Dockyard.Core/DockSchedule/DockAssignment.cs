using Dockyard.Core.Projects;

namespace Dockyard.Core.DockSchedule;

/// <summary>Ein Schiff liegt für ein Projekt in einem Zeitraum (ganze Tage, beide inklusive) in einem Dock.</summary>
public class DockAssignment
{
    private DockAssignment()
    {
        // für EF Core
    }

    public DockAssignment(int dockId, int projectId, DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw new DomainRuleException("Das Ende der Belegung liegt vor ihrem Beginn.");
        }

        DockId = dockId;
        ProjectId = projectId;
        From = from;
        To = to;
    }

    public int Id { get; private set; }

    public int DockId { get; private set; }

    public Dock? Dock { get; private set; }

    public int ProjectId { get; private set; }

    public Project? Project { get; private set; }

    public DateOnly From { get; private set; }

    public DateOnly To { get; private set; }

    public bool Overlaps(DateOnly from, DateOnly to) => From <= to && from <= To;
}
