using TEST_2.Entities;
using Microsoft.EntityFrameworkCore;

namespace TEST_2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Attendee> Attendees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Attendee>(config =>
            {
                config.ToTable("Attendees");
                config.HasKey(a => a.AtendeeId);
                config.Property(a => a.AtendeeId).ValueGeneratedOnAdd();
                config.Property(a => a.FirstName).HasMaxLength(50).IsRequired();
                config.Property(a => a.LastName).HasMaxLength(100).IsRequired();
                config.Property(a => a.Email).HasMaxLength(100).IsRequired();
                config.Property(a => a.Phone).HasMaxLength(9).IsRequired();
            });

            modelBuilder.Entity<VenueDetail>(config =>
            {
                config.ToTable("VenueDetails");
                config.HasKey(vd => vd.VenueId);
                config.Property(vd => vd.VenueId).ValueGeneratedOnAdd();
                config.Property(vd => vd.Accessibility).HasMaxLength(200).IsRequired();
                config.Property(vd => vd.ParkingSpace).IsRequired();
                config.Property(vd => vd.WebsiteURL).HasMaxLength(200).IsRequired(false);
                config.HasOne(vd => vd.Venue)
                      .WithOne(v => v.VenueDetail)
                      .HasForeignKey<VenueDetail>(vd => vd.VenueId);
            });

            modelBuilder.Entity<Venue>(config =>
            {
                config.ToTable("Venues");
                config.HasKey(v => v.VenueId);
                config.Property(v => v.VenueId).ValueGeneratedOnAdd();
                config.Property(v => v.Name).HasMaxLength(100).IsRequired();
                config.Property(v => v.Address).HasMaxLength(200).IsRequired();
                config.Property(v => v.Capacity).IsRequired();
                config.Property(v => v.Phone).HasMaxLength(9).IsRequired();
            });
        }
    }
}
