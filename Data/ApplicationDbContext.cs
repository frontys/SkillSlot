using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<WorkshopCategory> WorkshopCategories => Set<WorkshopCategory>();
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<WorkshopSession> WorkshopSessions => Set<WorkshopSession>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<WorkshopCategory>(entity =>
        {
            entity.HasIndex(c => c.Name).IsUnique();
        });

        builder.Entity<Workshop>(entity =>
        {
            entity.HasOne(w => w.Category)
                .WithMany(c => c.Workshops)
                .HasForeignKey(w => w.WorkshopCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<WorkshopSession>(entity =>
        {
            entity.HasOne(s => s.Workshop)
                .WithMany(w => w.Sessions)
                .HasForeignKey(s => s.WorkshopId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(s => new { s.TrainerId, s.StartsAtUtc, s.EndsAtUtc });
        });

        builder.Entity<Booking>(entity =>
        {
            entity.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.WorkshopSession)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.WorkshopSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(b => new { b.UserId, b.WorkshopSessionId })
                .HasFilter($"\"Status\" = {(int)BookingStatus.Active}")
                .IsUnique();
        });
    }
}
