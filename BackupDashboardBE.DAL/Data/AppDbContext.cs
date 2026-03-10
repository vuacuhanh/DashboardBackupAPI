using BackupDashboardBE.DAL.Entities;
using Microsoft.EntityFrameworkCore;
namespace BackupDashboardBE.DAL.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Company> Companies => Set<Company>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Resource> Resources => Set<Resource>();
        public DbSet<BackupLog> BackupLogs => Set<BackupLog>();
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Company ----------
            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("companies");

                entity.HasKey(c => c.Id);

                entity.Property(c => c.CompanyName).HasMaxLength(255).IsRequired();
                entity.Property(c => c.StorageLimitGb).HasPrecision(10, 3);
                entity.Property(c => c.UsedStorageGb).HasPrecision(18, 3).HasDefaultValue(0m);
                entity.Property(c => c.Email).HasMaxLength(255).IsRequired();
                entity.Property(c => c.Phone).HasMaxLength(20);
                entity.HasMany(c => c.Users)
                      .WithOne(u => u.Company)
                      .HasForeignKey(u => u.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Resources)
                      .WithOne(r => r.Company)
                      .HasForeignKey(r => r.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.BackupLogs)
                      .WithOne(b => b.Company)
                      .HasForeignKey(b => b.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- User ----------
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(u => u.Id);

                entity.HasIndex(u => u.Username).IsUnique();

                entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.FullName).HasMaxLength(255);
                entity.Property(u => u.Email).HasMaxLength(255);
                entity.Property(u => u.Role)
                      .HasConversion<string>()
                      .HasMaxLength(50)
                      .IsRequired();
            });

            // ---------- Resource ----------
            modelBuilder.Entity<Resource>(entity =>
            {
                entity.ToTable("resources");

                entity.HasKey(r => r.Id);

                entity.HasIndex(r => new { r.CompanyId, r.ResourceName }).IsUnique();

                entity.Property(r => r.ResourceName).HasMaxLength(255).IsRequired();
                entity.Property(r => r.ResourceType).HasMaxLength(50).IsRequired();
                entity.Property(r => r.OsType).HasMaxLength(100).IsRequired();
                entity.Property(r => r.CloudPath).HasMaxLength(500);
            });

            // ---------- BackupLog ----------
            modelBuilder.Entity<BackupLog>(entity =>
            {
                entity.ToTable("backup_logs");
                entity.HasKey(b => b.Id);

                entity.HasIndex(b => b.OriginalLogId).IsUnique(); 

                entity.HasIndex(b => new { b.CompanyId, b.CreatedAt });
                entity.HasIndex(b => new { b.ResourceId, b.CreatedAt });
                entity.HasIndex(b => b.State);

                entity.Property(b => b.State).HasMaxLength(20).IsRequired();
                entity.Property(b => b.ActionName).HasMaxLength(50);

                entity.Property(b => b.ProcessedGb).HasPrecision(10, 3);
                entity.Property(b => b.StoredGb).HasPrecision(10, 3);
                entity.Property(b => b.AddedGb).HasPrecision(10, 3);

                entity.HasOne(b => b.Resource).WithMany(r => r.BackupLogs).HasForeignKey(b => b.ResourceId).OnDelete(DeleteBehavior.Restrict);
            });

            // ---------- RefreshToken ----------
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.ToTable("refresh_tokens");

                entity.HasKey(rt => rt.Id);

                entity.Property(rt => rt.TokenHash).HasMaxLength(500).IsRequired();

                entity.HasIndex(rt => rt.UserId);

                entity.HasOne(rt => rt.User)
                      .WithMany(u => u.RefreshTokens)
                      .HasForeignKey(rt => rt.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}