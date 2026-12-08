using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FlashConnect.Entities;

namespace FlashConnect.Configers
{
    public class VpsServerConfig : IEntityTypeConfiguration<VpsServer>
    {
        public void Configure(EntityTypeBuilder<VpsServer> builder)
        {
            builder.ToTable("VpsServerTable");
            builder.HasMany(a => a.PackageCategories)
                   .WithMany(c => c.VpsServers)
                   .UsingEntity(j => j.ToTable("VpsServerPackageCategoryTable"));
            builder.HasMany(a => a.WireGuardSlotsList)
                   .WithOne(c => c.VpsServer);
            builder.Property(a => a.ServerName).HasMaxLength(250);
            builder.Property(a => a.Country).HasMaxLength(50);
            builder.Property(a => a.Host).HasMaxLength(250);
            builder.Property(a => a.SshUser).HasMaxLength(100);
            builder.Property(a => a.SshPassword).HasMaxLength(500);
            builder.Property(a => a.WireGuardInterface).HasMaxLength(50);
            builder.Property(a => a.ServerPublicKey).HasMaxLength(500);
            builder.Property(a => a.ServerPrivateKey).HasMaxLength(500);
            builder.Property(a => a.Endpoint).HasMaxLength(250);
            builder.Property(a => a.Port).HasMaxLength(10);
            builder.Property(a => a.Subnet).HasMaxLength(50);
            builder.Property(a => a.DNS).HasMaxLength(100);
            builder.Property(a => a.AllowedIPs).HasMaxLength(100);
        }
    }
}
