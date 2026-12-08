using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FlashConnect.Entities;

namespace FlashConnect.Configers
{
    /// <summary>
    /// WireGuardSlot 表配置
    /// 每台 VPS 预制 253 条，ClientIP 在 VPS 内唯一
    /// </summary>
    public class WireGuardSlotConfig : IEntityTypeConfiguration<WireGuardSlot>
    {
        public void Configure(EntityTypeBuilder<WireGuardSlot> builder)
        {
            builder.ToTable("WireGuardSlotTable");
            builder.HasOne<VpsServer>(a => a.VpsServer)
                   .WithMany(c => c.WireGuardSlotsList)
                   .HasForeignKey(a => a.VpsServerId);
            builder.Property(a => a.PrivateKey).HasMaxLength(500);
            builder.Property(a => a.PublicKey).HasMaxLength(500);
            builder.Property(a => a.ClientIP).HasMaxLength(50);
            builder.Property(a => a.AssignedUserId).HasMaxLength(100);

            // 同一台 VPS 上不能有相同 IP
            builder.HasIndex(w => new { w.VpsServerId, w.ClientIP })
                   .IsUnique()
                   .HasFilter("[isDelete] = 0 AND [VpsServerId] IS NOT NULL AND [ClientIP] IS NOT NULL");
        }
    }
}
