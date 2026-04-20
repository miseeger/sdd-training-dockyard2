using Dockyard.Core.Projects;

namespace Dockyard.Core.Tests.Projects;

[TestClass]
public sealed class ProjectKeyTests
{
    [TestMethod]
    public void Create_PadsNumberToTwoDigits()
    {
        var key = ProjectKey.Create("HFL", "PER", 2);

        Assert.AreEqual("HFL-PER-02", key.Value);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(100)]
    public void Create_NumberOutOfRange_IsRejected(int number)
    {
        Assert.ThrowsExactly<DomainRuleException>(() => ProjectKey.Create("HFL", "PER", number));
    }

    [TestMethod]
    [DataRow("hfl-per-02")]
    [DataRow("HFL-PER-2")]
    [DataRow("HFLPER02")]
    public void Parse_InvalidKey_IsRejected(string value)
    {
        Assert.ThrowsExactly<DomainRuleException>(() => ProjectKey.Parse(value));
    }

    [TestMethod]
    public void NextNumber_WithoutProjects_IsOne()
    {
        Assert.AreEqual(1, ProjectKey.NextNumber([]));
    }

    [TestMethod]
    public void NextNumber_UsesHighestExistingNumber()
    {
        Assert.AreEqual(4, ProjectKey.NextNumber(["HFL-PER-01", "HFL-PER-03", "HFL-PER-02"]));
    }
}
