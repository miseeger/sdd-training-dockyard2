using Dockyard.Core.Projects;

namespace Dockyard.Core.Tests.Projects;

[TestClass]
public sealed class ProjectTests
{
    private static readonly DateOnly s_today = new(2026, 10, 24);

    [TestMethod]
    public void NewProject_IsPlanned()
    {
        var project = CreateProject();

        Assert.AreEqual(ProjectStatus.Planned, project.Status);
        Assert.IsFalse(project.IsReadOnly);
    }

    [TestMethod]
    public void NewProject_WithEndBeforeStart_IsRejected()
    {
        Assert.ThrowsExactly<DomainRuleException>(() =>
            new Project(ProjectKey.Parse("HFL-PER-04"), 1, "Hüllenprüfung", new DateOnly(2026, 11, 10), new DateOnly(2026, 11, 9)));
    }

    [TestMethod]
    public void NewProject_WithoutTitle_IsRejected()
    {
        Assert.ThrowsExactly<DomainRuleException>(() =>
            new Project(ProjectKey.Parse("HFL-PER-04"), 1, "  ", new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 13)));
    }

    [TestMethod]
    public void Start_PlannedProject_BecomesActive()
    {
        var project = CreateProject();

        project.Start();

        Assert.AreEqual(ProjectStatus.Active, project.Status);
    }

    [TestMethod]
    public void Start_ActiveProject_IsRejected()
    {
        var project = CreateProject();
        project.Start();

        Assert.ThrowsExactly<DomainRuleException>(project.Start);
    }

    [TestMethod]
    public void Complete_BeforePlannedEnd_IsAllowed()
    {
        // Fachkonzept 4.3: Ein Projekt darf vor dem geplanten Ende abgeschlossen werden.
        var project = new Project(ProjectKey.Parse("HFL-PER-02"), 1, "Lebenserhaltung prüfen Perihel", new DateOnly(2026, 3, 9), new DateOnly(2026, 12, 15));
        project.Start();

        project.Complete(new DateOnly(2026, 3, 18), new DateOnly(2026, 3, 18));

        Assert.AreEqual(ProjectStatus.Completed, project.Status);
        Assert.AreEqual(new DateOnly(2026, 3, 18), project.CompletedOn);
        Assert.IsTrue(project.IsReadOnly);
    }

    [TestMethod]
    public void Complete_InTheFuture_IsRejected()
    {
        var project = CreateActiveProject();

        Assert.ThrowsExactly<DomainRuleException>(() => project.Complete(s_today.AddDays(1), s_today));
    }

    [TestMethod]
    public void Complete_BeforePlannedStart_IsRejected()
    {
        var project = CreateActiveProject();

        Assert.ThrowsExactly<DomainRuleException>(() => project.Complete(project.PlannedStart.AddDays(-1), s_today));
    }

    [TestMethod]
    public void Complete_PlannedProject_IsRejected()
    {
        var project = CreateProject();

        Assert.ThrowsExactly<DomainRuleException>(() => project.Complete(s_today, s_today));
    }

    [TestMethod]
    public void Cancel_WithReason_StoresReasonAndDate()
    {
        var project = CreateProject();

        project.Cancel("  Vom Kunden auf 2027 verschoben ", s_today);

        Assert.AreEqual(ProjectStatus.Cancelled, project.Status);
        Assert.AreEqual("Vom Kunden auf 2027 verschoben", project.CancellationReason);
        Assert.AreEqual(s_today, project.CancelledOn);
    }

    [TestMethod]
    public void Cancel_WithoutReason_IsRejected()
    {
        var project = CreateProject();

        Assert.ThrowsExactly<DomainRuleException>(() => project.Cancel(" ", s_today));
        Assert.AreEqual(ProjectStatus.Planned, project.Status);
    }

    [TestMethod]
    public void Cancel_CompletedProject_IsRejected()
    {
        var project = CreateActiveProject();
        project.Complete(s_today, s_today);

        Assert.ThrowsExactly<DomainRuleException>(() => project.Cancel("zu spät", s_today));
    }

    [TestMethod]
    public void UpdateDetails_CompletedProject_IsRejected()
    {
        var project = CreateActiveProject();
        project.Complete(s_today, s_today);

        Assert.ThrowsExactly<DomainRuleException>(() =>
            project.UpdateDetails("Neuer Titel", null, project.PlannedStart, project.PlannedEnd));
    }

    private static Project CreateProject() =>
        new(ProjectKey.Parse("HFL-PER-04"), 1, "Antriebswartung Perihel", new DateOnly(2026, 10, 19), new DateOnly(2026, 11, 6));

    private static Project CreateActiveProject()
    {
        var project = CreateProject();
        project.Start();
        return project;
    }
}
