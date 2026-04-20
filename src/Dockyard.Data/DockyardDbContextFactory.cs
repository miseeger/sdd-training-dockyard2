using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Dockyard.Data;

/// <summary>Nur für die EF-Core-Werkzeuge (dotnet ef migrations …). Zur Laufzeit konfiguriert Dockyard.Web den Kontext.</summary>
internal sealed class DockyardDbContextFactory : IDesignTimeDbContextFactory<DockyardDbContext>
{
    public DockyardDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DockyardDbContext>()
            .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=DockyardDb;Trusted_Connection=True")
            .Options;
        return new DockyardDbContext(options);
    }
}
