using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Models;

namespace WinFormsApp2.Data
{
    public class AppDbContext : DbContext
    {
        private const string ConnectionString = "Data Source=app.db";

        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                        .HasIndex(u => u.Email)
                        .IsUnique();
        }
    }
}
