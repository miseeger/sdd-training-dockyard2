using Dockyard.Core.Ships;

namespace Dockyard.Core.Projects;

/// <summary>Ein Wartungsauftrag für ein Schiff. Fachregeln siehe docs/fachkonzept.md, Abschnitt 4.</summary>
public class Project
{
    public const int MaxTitleLength = 120;
    public const int MaxReasonLength = 500;

    private Project()
    {
        // für EF Core
    }

    public Project(ProjectKey key, int shipId, string title, DateOnly plannedStart, DateOnly plannedEnd, string? description = null)
    {
        Key = key.Value;
        ShipId = shipId;
        SetTitle(title);
        SetPlan(plannedStart, plannedEnd);
        Description = Normalize(description);
        Status = ProjectStatus.Planned;
    }

    public int Id { get; private set; }

    public string Key { get; private set; } = string.Empty;

    public int ShipId { get; private set; }

    public Ship? Ship { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public DateOnly PlannedStart { get; private set; }

    public DateOnly PlannedEnd { get; private set; }

    public ProjectStatus Status { get; private set; }

    public DateOnly? CompletedOn { get; private set; }

    public DateOnly? CancelledOn { get; private set; }

    public string? CancellationReason { get; private set; }

    /// <summary>Archivierte Projekte fehlen in der Projektliste; ihr Status bleibt „Abgeschlossen“.</summary>
    public bool IsArchived { get; private set; }

    public DateOnly? ArchivedOn { get; private set; }

    public string? ArchiveReason { get; private set; }


    /// <summary>Abgeschlossene und stornierte Projekte sind schreibgeschützt.</summary>
    public bool IsReadOnly => Status is ProjectStatus.Completed or ProjectStatus.Cancelled;

    public void UpdateDetails(string title, string? description, DateOnly plannedStart, DateOnly plannedEnd)
    {
        EnsureEditable();
        SetTitle(title);
        SetPlan(plannedStart, plannedEnd);
        Description = Normalize(description);
    }

    public void Start()
    {
        if (Status != ProjectStatus.Planned)
        {
            throw new DomainRuleException("Nur geplante Projekte können gestartet werden.");
        }

        Status = ProjectStatus.Active;
    }

    public void Complete(DateOnly completedOn, DateOnly today)
    {
        if (Status != ProjectStatus.Active)
        {
            throw new DomainRuleException("Nur aktive Projekte können abgeschlossen werden.");
        }

        if (completedOn > today)
        {
            throw new DomainRuleException("Das Abschlussdatum darf nicht in der Zukunft liegen.");
        }

        if (completedOn < PlannedStart)
        {
            throw new DomainRuleException("Das Abschlussdatum liegt vor dem geplanten Beginn.");
        }

        Status = ProjectStatus.Completed;
        CompletedOn = completedOn;
    }

    public void Cancel(string reason, DateOnly today)
    {
        if (Status is not (ProjectStatus.Planned or ProjectStatus.Active))
        {
            throw new DomainRuleException("Nur geplante oder aktive Projekte können storniert werden.");
        }

        CancellationReason = RequireReason(reason, "Bitte einen Grund für die Stornierung angeben.");
        CancelledOn = today;
        Status = ProjectStatus.Cancelled;
    }

    /// <summary>Archiviert ein abgeschlossenes Projekt (Fachkonzept 4.7). Der Status bleibt „Abgeschlossen“.</summary>
    public void Archive(string reason, DateOnly today)
    {
        if (Status != ProjectStatus.Completed)
        {
            throw new DomainRuleException("Nur abgeschlossene Projekte können archiviert werden.");
        }

        if (IsArchived)
        {
            throw new DomainRuleException("Das Projekt ist bereits archiviert.");
        }

        ArchiveReason = RequireReason(reason, "Bitte eine Begründung für die Archivierung angeben.");
        ArchivedOn = today;
        IsArchived = true;
    }

    private void EnsureEditable()
    {
        if (IsReadOnly)
        {
            throw new DomainRuleException("Abgeschlossene und stornierte Projekte können nicht mehr bearbeitet werden.");
        }
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainRuleException("Der Titel fehlt.");
        }

        if (title.Trim().Length > MaxTitleLength)
        {
            throw new DomainRuleException($"Der Titel darf höchstens {MaxTitleLength} Zeichen lang sein.");
        }

        Title = title.Trim();
    }

    private void SetPlan(DateOnly plannedStart, DateOnly plannedEnd)
    {
        if (plannedEnd < plannedStart)
        {
            throw new DomainRuleException("Das geplante Ende liegt vor dem geplanten Beginn.");
        }

        PlannedStart = plannedStart;
        PlannedEnd = plannedEnd;
    }

    private static string RequireReason(string? reason, string message)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainRuleException(message);
        }

        var trimmed = reason.Trim();
        if (trimmed.Length > MaxReasonLength)
        {
            throw new DomainRuleException($"Die Begründung darf höchstens {MaxReasonLength} Zeichen lang sein.");
        }

        return trimmed;
    }

    private static string? Normalize(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
