using Karakterapi2.Models;
using Microsoft.EntityFrameworkCore;

namespace Karakterapi2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
        public DbSet<Oyuncu> Oyuncular => Set<Oyuncu>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Oyuncu>()
                .Property(o => o.Ad)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Oyuncu>()
                .Property(o => o.Rol)
                .HasMaxLength(100);

            modelBuilder.Entity<Oyuncu>()
                .Property(o => o.Film)
                .HasMaxLength(150);
        }
    }
}