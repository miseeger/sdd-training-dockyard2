using Dockyard.Core.DockSchedule;

namespace Dockyard.Core.Tests.DockSchedule;

[TestClass]
public sealed class DockAssignmentTests
{
    [TestMethod]
    public void NewAssignment_EndingBeforeStart_IsRejected()
    {
        Assert.ThrowsExactly<DomainRuleException>(() =>
            new DockAssignment(1, 1, new DateOnly(2026, 11, 13), new DateOnly(2026, 11, 2)));
    }

    [TestMethod]
    [DataRow(2026, 11, 13, 2026, 11, 20, true)]
    [DataRow(2026, 10, 1, 2026, 11, 2, true)]
    [DataRow(2026, 11, 14, 2026, 11, 20, false)]
    [DataRow(2026, 10, 1, 2026, 11, 1, false)]
    public void Overlaps_ComparesWholeDaysInclusive(int fy, int fm, int fd, int ty, int tm, int td, bool expected)
    {
        var assignment = new DockAssignment(4, 1, new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 13));

        Assert.AreEqual(expected, assignment.Overlaps(new DateOnly(fy, fm, fd), new DateOnly(ty, tm, td)));
    }
}
