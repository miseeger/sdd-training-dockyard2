using Dockyard.Core.Projects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dockyard.Data.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.Property(p => p.Key).HasMaxLength(10).IsFixedLength();
        builder.HasIndex(p => p.Key).IsUnique();
        builder.Property(p => p.Title).HasMaxLength(Project.MaxTitleLength);
        builder.Property(p => p.Description).HasMaxLength(2000);

        // Status als Text, damit die Datenbank ohne Code lesbar bleibt.
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(p => p.CancellationReason).HasMaxLength(Project.MaxReasonLength);
        builder.Property(p => p.ArchiveReason).HasMaxLength(Project.MaxReasonLength);

        builder.HasOne(p => p.Ship).WithMany().HasForeignKey(p => p.ShipId).OnDelete(DeleteBehavior.Restrict);
    }
}
