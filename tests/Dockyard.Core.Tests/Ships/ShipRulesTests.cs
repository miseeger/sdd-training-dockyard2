using Dockyard.Core.Ships;

namespace Dockyard.Core.Tests.Ships;

[TestClass]
public sealed class ShipRulesTests
{
    [TestMethod]
    public void Validate_ValidShip_HasNoErrors()
    {
        Assert.IsEmpty(ShipRules.Validate("TG3", "Tiefgrund III"));
    }

    [TestMethod]
    [DataRow("tg3")]
    [DataRow("TG")]
    [DataRow(null)]
    public void Validate_InvalidCode_ReportsError(string? code)
    {
        Assert.HasCount(1, ShipRules.Validate(code, "Tiefgrund III"));
    }

    [TestMethod]
    public void Validate_MissingName_ReportsError()
    {
        Assert.HasCount(1, ShipRules.Validate("TG3", ""));
    }
}
