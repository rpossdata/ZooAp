using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZooAPI.Models.Entities;

namespace ZooAPI.Data.Configurations;

public class ParcelConfiguration : IEntityTypeConfiguration<Parcel>
{
    public void Configure(EntityTypeBuilder<Parcel> builder)
    {
        builder.ToTable("Parcels");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ParcelNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.RegionName)
            .IsRequired()
            .HasMaxLength(100);

        // Typ kolumny spatial ustawiany w ApplicationDbContext (PostGIS vs SQLite/NTS)
        builder.Property(p => p.Geometry).IsRequired();

        builder.Property(p => p.AreaHa)
            .HasPrecision(12, 4);

        builder.HasIndex(p => p.ParcelNumber)
            .IsUnique();
    }
}
