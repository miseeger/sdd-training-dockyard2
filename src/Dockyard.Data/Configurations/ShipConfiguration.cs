using Dockyard.Core.Ships;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dockyard.Data.Configurations;

internal sealed class ShipConfiguration : IEntityTypeConfiguration<Ship>
{
    public void Configure(EntityTypeBuilder<Ship> builder)
    {
        builder.Property(s => s.Code).HasMaxLength(3).IsFixedLength();
        builder.Property(s => s.Name).HasMaxLength(ShipRules.MaxNameLength);
        builder.Property(s => s.ShipType).HasMaxLength(60);
        builder.HasIndex(s => new { s.CustomerId, s.Code }).IsUnique();
        builder.HasOne(s => s.Customer).WithMany().HasForeignKey(s => s.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }
}
