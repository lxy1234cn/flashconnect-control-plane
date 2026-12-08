using Microsoft.EntityFrameworkCore;
using FlashConnect.Entities;

namespace FlashConnect.Configers
{
    public class PackageCategoryConfig: IEntityTypeConfiguration<PackageCategory>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PackageCategory> builder)
        {
            builder.ToTable("PackageCategoryTable");
            builder.Property(a => a.PackageName).HasMaxLength(50);
            builder.Property(a => a.PackageDescription).HasMaxLength(250);
        }
    }
}
