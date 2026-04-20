using Dockyard.Core.Customers;

namespace Dockyard.Core.Ships;

public class Ship
{
    private Ship()
    {
        // für EF Core
    }

    public Ship(int customerId, string code, string name, string shipType)
    {
        ShipRules.EnsureValid(code, name);
        CustomerId = customerId;
        Code = code;
        Name = name;
        ShipType = shipType;
    }

    public int Id { get; private set; }

    public int CustomerId { get; private set; }

    public Customer? Customer { get; private set; }

    /// <summary>Dreistelliges Kürzel, Teil des Projektschlüssels (z. B. <c>PER</c>).</summary>
    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string ShipType { get; private set; } = string.Empty;
}
