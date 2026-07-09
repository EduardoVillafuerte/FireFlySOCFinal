using Microsoft.EntityFrameworkCore;

namespace FireFlySOC.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Asset> Assets { get; set; }
        public DbSet<Risk> Risks { get; set; }
        public DbSet<Control> Controls { get; set; }
        public DbSet<Observation> Observations { get; set; }
        public DbSet<SystemSetting> SystemSettings { get; set; }
        public DbSet<Empresa> Empresas { get; set; }

        public DbSet<ResidualSnapshot> ResidualSnapshots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Risk>()
                .HasOne<Asset>()
                .WithMany()
                .HasForeignKey(r => r.AssetId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Asset>()
                .HasOne<Empresa>()
                .WithMany()
                .HasForeignKey(a => a.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}