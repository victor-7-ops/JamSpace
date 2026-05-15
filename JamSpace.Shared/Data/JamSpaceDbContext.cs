using Microsoft.EntityFrameworkCore;
using JamSpace.Shared.Models;

namespace JamSpace.Shared.Data;

public class JamSpaceDbContext : DbContext
{
    public JamSpaceDbContext(DbContextOptions<JamSpaceDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Band> Bands { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingEquipment> BookingEquipment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Band -> User (Nullable for Walk-ins)
        modelBuilder.Entity<Band>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bands)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Configure Booking -> Band
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Band)
            .WithMany(band => band.Bookings)
            .HasForeignKey(b => b.BandId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Booking -> Room
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Room)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure Booking -> User (BookedByUserId)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.BookedByUser)
            .WithMany()
            .HasForeignKey(b => b.BookedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Configure BookingEquipment -> Booking
        modelBuilder.Entity<BookingEquipment>()
            .HasOne(be => be.Booking)
            .WithMany(b => b.BookingEquipments)
            .HasForeignKey(be => be.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure BookingEquipment -> Equipment
        modelBuilder.Entity<BookingEquipment>()
            .HasOne(be => be.Equipment)
            .WithMany(e => e.BookingEquipments)
            .HasForeignKey(be => be.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
