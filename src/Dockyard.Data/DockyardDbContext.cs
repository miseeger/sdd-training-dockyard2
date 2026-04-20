using Dockyard.Core.Customers;
using Dockyard.Core.DockSchedule;
using Dockyard.Core.Projects;
using Dockyard.Core.Ships;
using Microsoft.EntityFrameworkCore;

namespace Dockyard.Data;

public class DockyardDbContext(DbContextOptions<DockyardDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Ship> Ships => Set<Ship>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<Dock> Docks => Set<Dock>();

    public DbSet<DockAssignment> DockAssignments => Set<DockAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DockyardDbContext).Assembly);
    }
}
