using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ZooAPI.Models.Entities;

namespace ZooAPI.Data.Configurations;

public class FarmParcelConfiguration : IEntityTypeConfiguration<FarmParcel>
{
    public void Configure(EntityTypeBuilder<FarmParcel> builder)
    {
        builder.ToTable("FarmParcels");

        builder.HasKey(fp => fp.Id);

        builder.Property(fp => fp.CropType)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(fp => fp.Farm)
            .WithMany(f => f.FarmParcels)
            .HasForeignKey(fp => fp.FarmId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(fp => fp.Parcel)
            .WithMany(p => p.FarmParcels)
            .HasForeignKey(fp => fp.ParcelId)
            .OnDelete(DeleteBehavior.Restrict);

        // Jedna działka może być przypisana do danego gospodarstwa tylko raz
        builder.HasIndex(fp => new { fp.FarmId, fp.ParcelId })
            .IsUnique();
    }
}
