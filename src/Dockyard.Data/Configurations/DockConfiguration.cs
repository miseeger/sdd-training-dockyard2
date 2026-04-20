using Dockyard.Core.DockSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dockyard.Data.Configurations;

internal sealed class DockConfiguration : IEntityTypeConfiguration<Dock>
{
    public void Configure(EntityTypeBuilder<Dock> builder)
    {
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Name).HasMaxLength(40);

        // Die Docks sind Stammdaten der Werft und ändern sich nur mit einer Migration.
        builder.HasData(
            new Dock(1, "Dock 1", 1),
            new Dock(2, "Dock 2", 2),
            new Dock(3, "Dock 3", 3),
            new Dock(4, "Dock 4", 4));
    }
}
