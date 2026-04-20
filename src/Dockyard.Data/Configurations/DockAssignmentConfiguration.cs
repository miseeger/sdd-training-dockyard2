using Dockyard.Core.DockSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dockyard.Data.Configurations;

internal sealed class DockAssignmentConfiguration : IEntityTypeConfiguration<DockAssignment>
{
    public void Configure(EntityTypeBuilder<DockAssignment> builder)
    {
        builder.HasOne(a => a.Dock).WithMany().HasForeignKey(a => a.DockId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(a => a.Project).WithMany().HasForeignKey(a => a.ProjectId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => new { a.DockId, a.From });
    }
}
