using CodeFirstRelationPratik.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstRelationPratik.Data;

public class PatikaSecondDbContext : DbContext
{
    // DbSets
    public DbSet<User> Users => Set<User>();
    public DbSet<Post> Posts => Set<Post>();

    // Veritabanı bağlantısı
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // DB adı: PatikaCodeFirstDb2
            var conn = "Server=(localdb)\\MSSQLLocalDB;Database=PatikaCodeFirstDb2;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(conn);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tablo adlarını garanti altına al (istenen: Users, Posts)
        modelBuilder.Entity<User>().ToTable("Users");
        modelBuilder.Entity<Post>().ToTable("Posts");

        // User -> Posts (1-N) ilişki
        modelBuilder.Entity<Post>()
            .HasOne(p => p.User)
            .WithMany(u => u.Posts)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade); // bir kullanıcı silinirse postları da silinsin

        // Basit kolon yapılandırmaları
        modelBuilder.Entity<User>(e =>
        {
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.Property(x => x.Email).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Post>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(100).IsRequired();
            e.Property(x => x.Content).IsRequired();
        });
    }
}
