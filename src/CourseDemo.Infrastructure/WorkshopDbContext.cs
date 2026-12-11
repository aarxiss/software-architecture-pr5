using CourseDemo.Domain;
using Microsoft.EntityFrameworkCore;

namespace CourseDemo.Infrastructure;
public sealed class WorkshopDbContext(DbContextOptions<WorkshopDbContext> options) : DbContext(options)
{
    public DbSet<Workshop> Workshops => Set<Workshop>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var workshop = modelBuilder.Entity<Workshop>();
        workshop.HasKey(x => x.Id);
        workshop.Property(x => x.Title).HasConversion(x => x.Value, value => new WorkshopTitle(value));
        workshop.Property(x => x.Version).IsConcurrencyToken();
        workshop.HasMany(x => x.Registrations).WithOne()
            .HasForeignKey("WorkshopId").OnDelete(DeleteBehavior.Cascade);
        workshop.Navigation(x => x.Registrations).HasField("_registrations")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        var registration = modelBuilder.Entity<Registration>();
        registration.HasKey(x => x.Id);
        registration.Property(x => x.Id).ValueGeneratedNever();
        registration.HasIndex("WorkshopId", nameof(Registration.AttendeeId)).IsUnique();
    }
}
