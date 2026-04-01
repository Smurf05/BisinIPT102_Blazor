using IPT102BisInDomain.Models;
using Microsoft.EntityFrameworkCore;

namespace IPT102BisInFramework.Data
{
    public class BisinDbContext : DbContext
    {
        public BisinDbContext(DbContextOptions<BisinDbContext> options) : base(options)
        {
        }

        public DbSet<ResidentModel> Residents { get; set; }
        public DbSet<UserAccountModel> UserAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ResidentModel>(entity =>
            {
                entity.ToTable("Residents");
                entity.HasKey(e => e.Rid);

                entity.Property(e => e.Code).HasMaxLength(50);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.MiddleName).HasMaxLength(100);
                entity.Property(e => e.Gender).HasMaxLength(10);
                entity.Property(e => e.CivilStatus).HasMaxLength(20);
                entity.Property(e => e.DateOfBirth).HasColumnType("date");
            });

            modelBuilder.Entity<UserAccountModel>(entity =>
            {
                entity.ToTable("UserAccounts");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.UserName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2");

                entity.HasIndex(e => e.UserName).IsUnique();
            });
        }
    }
}