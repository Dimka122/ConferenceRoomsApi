using Conference_Rooms_Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace Conference_Rooms_Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomService> Services => Set<RoomService>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingServiceItem> BookingServices => Set<BookingServiceItem>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Room>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Name).HasMaxLength(100).IsRequired();
            e.Property(r => r.BaseHourlyRate).HasPrecision(18, 2);
            e.HasIndex(r => new { r.IsActive, r.Capacity });
        });

        mb.Entity<RoomService>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Name).HasMaxLength(100).IsRequired();
            e.Property(s => s.Price).HasPrecision(18, 2);
            e.HasOne(s => s.Room).WithMany(r => r.Services).HasForeignKey(s => s.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Booking>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.TotalPrice).HasPrecision(18, 2);
            e.Property(b => b.PriceDetails).HasMaxLength(2000);
            e.HasOne(b => b.Room).WithMany(r => r.Bookings).HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);   // сохраняем историю броней
            e.HasIndex(b => new { b.RoomId, b.StartsAtUtc, b.EndsAtUtc }); // быстрый поиск конфликтов
        });

        mb.Entity<BookingServiceItem>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Name).HasMaxLength(100).IsRequired();
            e.Property(s => s.Price).HasPrecision(18, 2);
            e.HasOne(s => s.Booking).WithMany(b => b.Services).HasForeignKey(s => s.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

