using Dockyard.Core.Projects;

namespace Dockyard.Core.Tests.Projects;

[TestClass]
public sealed class ProjectArchiveTests
{
    private static readonly DateOnly s_today = new(2026, 10, 25);

    [TestMethod]
    public void Archive_CompletedProject_IsArchivedAndStaysCompleted()
    {
        var project = CreateCompletedProject();

        project.Archive("  Jahresinspektion 2023, abgerechnet  ", s_today);

        Assert.IsTrue(project.IsArchived);
        Assert.AreEqual(s_today, project.ArchivedOn);
        Assert.AreEqual("Jahresinspektion 2023, abgerechnet", project.ArchiveReason);
        Assert.AreEqual(ProjectStatus.Completed, project.Status);
    }

    [TestMethod]
    public void Archive_PlannedProject_IsRejected()
    {
        var project = CreateProject();

        Assert.ThrowsExactly<DomainRuleException>(() => project.Archive("Begründung", s_today));
        Assert.IsFalse(project.IsArchived);
    }

    [TestMethod]
    public void Archive_ActiveProject_IsRejected()
    {
        var project = CreateProject();
        project.Start();

        var exception = Assert.ThrowsExactly<DomainRuleException>(() => project.Archive("Begründung", s_today));
        Assert.AreEqual("Nur abgeschlossene Projekte können archiviert werden.", exception.Message);
    }

    [TestMethod]
    public void Archive_CancelledProject_IsRejected()
    {
        var project = CreateProject();
        project.Cancel("Vom Kunden verschoben", s_today);

        Assert.ThrowsExactly<DomainRuleException>(() => project.Archive("Begründung", s_today));
    }

    [TestMethod]
    public void Archive_AlreadyArchivedProject_IsRejected()
    {
        var project = CreateCompletedProject();
        project.Archive("Erledigt", s_today);

        var exception = Assert.ThrowsExactly<DomainRuleException>(() => project.Archive("Noch einmal", s_today));
        Assert.AreEqual("Das Projekt ist bereits archiviert.", exception.Message);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Archive_WithoutReason_IsRejected(string reason)
    {
        var project = CreateCompletedProject();

        var exception = Assert.ThrowsExactly<DomainRuleException>(() => project.Archive(reason, s_today));
        Assert.AreEqual("Bitte eine Begründung für die Archivierung angeben.", exception.Message);
        Assert.IsFalse(project.IsArchived);
    }

    [TestMethod]
    public void Archive_WithTooLongReason_IsRejected()
    {
        var project = CreateCompletedProject();

        Assert.ThrowsExactly<DomainRuleException>(() =>
            project.Archive(new string('x', Project.MaxReasonLength + 1), s_today));
        Assert.IsFalse(project.IsArchived);
    }

    private static Project CreateProject() =>
        new(ProjectKey.Parse("NSL-KOR-01"), 1, "Jahresinspektion Kormoran 2023", new DateOnly(2023, 6, 5), new DateOnly(2023, 6, 16));

    private static Project CreateCompletedProject()
    {
        var project = CreateProject();
        project.Start();
        project.Complete(new DateOnly(2023, 6, 15), s_today);
        return project;
    }
}
