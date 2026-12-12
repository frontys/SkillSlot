using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Models;

namespace SkillSlot.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<WorkshopCategory> WorkshopCategories => Set<WorkshopCategory>();
    public DbSet<Workshop> Workshops => Set<Workshop>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<WorkshopSession> WorkshopSessions => Set<WorkshopSession>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<WorkshopCategory>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Workshop>().Property(x => x.Title).HasMaxLength(120).IsRequired();
        builder.Entity<Workshop>().Property(x => x.Description).HasMaxLength(1500).IsRequired();
        builder.Entity<Booking>().HasIndex(x => new { x.UserId, x.WorkshopSessionId });
        builder.Entity<Booking>().HasOne(x => x.User).WithMany(x => x.Bookings)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Booking>().HasOne(x => x.WorkshopSession).WithMany(x => x.Bookings)
            .HasForeignKey(x => x.WorkshopSessionId).OnDelete(DeleteBehavior.Cascade);
    }
}
