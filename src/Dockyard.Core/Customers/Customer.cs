namespace Dockyard.Core.Customers;

/// <summary>Eine Reederei oder Bergbaugesellschaft, für die die GSC Schiffe wartet.</summary>
public class Customer
{
    private Customer()
    {
        // für EF Core
    }

    public Customer(string code, string name)
    {
        Code = code;
        Name = name;
    }

    public int Id { get; private set; }

    /// <summary>Dreistelliges Kürzel, Teil des Projektschlüssels (z. B. <c>HFL</c>).</summary>
    public string Code { get; private set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
