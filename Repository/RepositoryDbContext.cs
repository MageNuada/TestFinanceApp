using Microsoft.EntityFrameworkCore;
using Repository.Models;

namespace Repository;

public class RepositoryDbContext : DbContext
{
    public DbSet<Currency> Currencies { get; set; }
    public DbSet<User> Users { get; set; }

    public RepositoryDbContext()
    : base()
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            //optionsBuilder.UseSqlite("Data Source=c://temp//currency_app.db");
        }
    }

    public RepositoryDbContext(DbContextOptions<RepositoryDbContext> options)
    : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(e => e.Rate);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name)
                  .IsRequired()
                  .HasMaxLength(100);
            entity.Property(e => e.Password)
                  .IsRequired()
                  .HasMaxLength(255);
            entity.HasMany(e => e.FavoriteCurrencies).WithMany();
        });
    }
}
