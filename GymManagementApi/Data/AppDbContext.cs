using GymManagementApi.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public virtual DbSet<User> Users => Set<User>();
    public virtual DbSet<Package> Packages => Set<Package>();
    public virtual DbSet<Member> Members => Set<Member>();
    public virtual DbSet<Payment> Payments => Set<Payment>();
    public virtual DbSet<Attendance> Attendances => Set<Attendance>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Role).HasConversion<string>(); // store enum as text in SQLite
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Price).HasColumnType("decimal(10,2)");
            entity.HasIndex(p => p.Name);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Gender).HasConversion<string>();
            entity.HasIndex(m => m.Name);
            entity.HasIndex(m => m.Phone);
            entity.HasIndex(m => m.SubscriptionEndDate);
            entity.HasOne(m => m.Package)
                  .WithMany()
                  .HasForeignKey(m => m.PackageId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Amount).HasColumnType("decimal(10,2)");
            entity.Property(p => p.Type).HasConversion<string>();
            entity.HasIndex(p => p.PaymentDate);
            entity.HasOne(p => p.Member)
                  .WithMany()
                  .HasForeignKey(p => p.MemberId)
                  .OnDelete(DeleteBehavior.SetNull);//Cascade
            entity.HasOne(p => p.Package)
                  .WithMany()
                  .HasForeignKey(p => p.PackageId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.AttendanceDate);
            entity.HasIndex(a => new { a.MemberId, a.AttendanceDate }).IsUnique(); // spec: cannot check in twice same day
            entity.HasOne(a => a.Member)
                  .WithMany()
                  .HasForeignKey(a => a.MemberId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // No HasData seed here on purpose: PasswordHasher output is randomly salted per call,
        // so a hash can't be safely hardcoded as static migration data. The admin user is
        // seeded at runtime instead — see DbSeeder.SeedAsync, called once from Program.cs on startup.
    }
}