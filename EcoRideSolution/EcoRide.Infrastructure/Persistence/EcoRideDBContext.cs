using EcoRide.Domain;
using EcoRide.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace EcoRide.Infrastructure.Persistence
{
    public class EcoRideDBContext : DbContext
    {
        public EcoRideDBContext(DbContextOptions<EcoRideDBContext> options) : base(options)
        {
        }

        public DbSet<Trip> Trips { get; set; }
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        public DbSet<ProcessedInboxMessage> ProcessedInboxMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trip>(entity =>
            {
                entity.ToTable("Trips");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.UserId).IsRequired();
                entity.Property(t => t.Status).IsRequired().HasMaxLength(50);
                entity.Property(t => t.BatteryPorcentage).IsRequired();
                entity.Property(t => t.Vehicle).IsRequired();

                entity.OwnsOne(t => t.CurrentLocation, location =>
                {
                    location.Property(l => l.Latitude)
                            .HasColumnName("StartLatitude")
                            .HasColumnType("decimal(18,6)")
                            .IsRequired();

                    location.Property(l => l.Longitude)
                            .HasColumnName("StartLongitude")
                            .HasColumnType("decimal(18,6)")
                            .IsRequired(); ;
                });

                entity.Ignore(t => t.DomainEvents);

            });
        }
    }
}
