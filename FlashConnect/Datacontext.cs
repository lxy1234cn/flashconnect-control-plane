using Microsoft.EntityFrameworkCore;
using FlashConnect.Configers;
using FlashConnect.Entities;

namespace FlashConnect
{
    //Server=<DB_HOST>;Database=<DB_NAME>;User Id=<DB_USER>;Password=<DB_PASSWORD>;TrustServerCertificate=true;
    //Server = (localdb)\\mssqllocaldb;DataBase = FlashConnectDb;Trusted_Connection = true;TrustServerCertificate = true;
    public class Datacontext:DbContext
    {
        public Datacontext(DbContextOptions<Datacontext> options) : base(options){}
        public DbSet<Account> AccountTable { get; set; }
        public DbSet<AccountMappingCaptcha> AccountMappingCaptchaTable { get; set; }
        public DbSet<AccountTopUp> AccountTopUpTable { get; set; }
        public DbSet<TopUpOrderRecords> TopUpOrderRecordsTable { get; set; }
        public DbSet<PackageCategory> PackageCategoryTable { get; set; }
        public DbSet<VpsServer> VpsServerTable { get; set; }
        public DbSet<WireGuardSlot> WireGuardSlotTable { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new VpsServerConfig());
            modelBuilder.ApplyConfiguration(new WireGuardSlotConfig());
            modelBuilder.ApplyConfiguration(new PackageCategoryConfig());
        }
    }
}
