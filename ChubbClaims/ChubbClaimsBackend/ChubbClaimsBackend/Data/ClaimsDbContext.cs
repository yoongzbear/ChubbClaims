using ChubbClaimsBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace ChubbClaimsBackend.Data;

public class ClaimsDbContext(DbContextOptions<ClaimsDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<ClaimActivity> ClaimActivities => Set<ClaimActivity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).HasMaxLength(64).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.Property(u => u.Name).HasMaxLength(128).IsRequired();
            entity.Property(u => u.Address).HasMaxLength(256).IsRequired();
            entity.Property(u => u.Phone).HasMaxLength(32).IsRequired();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasData(
                new User
                {
                    Id = 1,
                    Username = "jane",
                    Email = "jane@example.com",
                    Name = "Jane Doe",
                    Address = "1 Claim Street",
                    Phone = "555-0101",
                    Role = UserRole.Claimant
                },
                new User
                {
                    Id = 2,
                    Username = "alex",
                    Email = "alex@chubb.example",
                    Name = "Alex Lee",
                    Address = "100 Staff Avenue",
                    Phone = "555-0102",
                    Role = UserRole.Staff
                },
                new User
                {
                    Id = 3,
                    Username = "sam",
                    Email = "sam@chubb.example",
                    Name = "Sam Patel",
                    Address = "100 Staff Avenue",
                    Phone = "555-0103",
                    Role = UserRole.Staff
                },
                new User
                {
                    Id = 4,
                    Username = "morgan",
                    Email = "morgan@chubb.example",
                    Name = "Morgan Chen",
                    Address = "200 Manager Road",
                    Phone = "555-0104",
                    Role = UserRole.Manager
                });
        });

        modelBuilder.Entity<Claim>(entity =>
        {
            entity.Property(c => c.Description).HasMaxLength(4000).IsRequired();
            entity.Property(c => c.Amount).HasPrecision(18, 2);
            entity.HasOne(c => c.User)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(c => c.AssignedStaff)
                .WithMany(u => u.AssignedClaims)
                .HasForeignKey(c => c.AssignedStaffId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(c => c.Status);
            entity.HasIndex(c => c.UserId);
            entity.HasIndex(c => c.AssignedStaffId);
        });

        modelBuilder.Entity<ClaimActivity>(entity =>
        {
            entity.Property(a => a.Note).HasMaxLength(4000).IsRequired();
            entity.HasOne(a => a.Claim)
                .WithMany(c => c.Activities)
                .HasForeignKey(a => a.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(a => a.Author)
                .WithMany()
                .HasForeignKey(a => a.AuthorUserId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(a => a.ClaimId);
        });
    }
}
