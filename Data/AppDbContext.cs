using TEST_2.Entities;
using Microsoft.EntityFrameworkCore;

namespace TEST_2.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Registration> Registrations { get; set; }
        public DbSet<Event> Events { get; set; }
         public DbSet<VenueDetail> VenueDetails { get; set; }

        public DbSet<Venue> Venues { get; set; }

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

            modelBuilder.Entity<Event>(config =>
            {
                config.ToTable("Events");
                config.HasKey(e => e.EventId);
                config.Property(e => e.EventId).ValueGeneratedOnAdd();
                config.Property(e => e.Name).HasMaxLength(50).IsRequired();
                config.Property(e => e.EventDate).IsRequired();
                config.Property(e => e.TicketPrice).HasColumnType("decimal(10,2)").IsRequired();
                config.Property(e => e.Status).HasMaxLength(50).IsRequired();
                config.HasOne(e => e.Venue)
                      .WithMany(v => v.Events)
                      .HasForeignKey(e => e.VenueId);
            });

            modelBuilder.Entity<Registration>(config =>
            {
                config.ToTable("Registrations");
                config.HasKey(r => new { r.AttendeeId, r.EventId });
                config.Property(r => r.RegisteredAt).IsRequired();
                config.Property(r => r.SeatNumber).HasMaxLength(10).IsRequired(false);
                config.HasOne(r => r.Attendee)
                      .WithMany(a => a.Registrations)
                      .HasForeignKey(r => r.AttendeeId);
                config.HasOne(r => r.Event)
                      .WithMany(e => e.Registrations)
                      .HasForeignKey(r => r.EventId);
            });
        }
    }
}
