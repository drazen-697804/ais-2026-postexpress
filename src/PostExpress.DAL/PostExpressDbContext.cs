using Microsoft.EntityFrameworkCore;
using PostExpress.DAL.Models;

namespace PostExpress.DAL;

public class PostExpressDbContext : DbContext
{
    public PostExpressDbContext(DbContextOptions<PostExpressDbContext> options) : base(options)
    {
    }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<ShipmentStatusHistory> ShipmentStatusHistories => Set<ShipmentStatusHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>(e =>
        {
            e.Property(r => r.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(r => r.Name).IsUnique();
            e.HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Courier" },
                new Role { Id = 3, Name = "User" });
        });

        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            e.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            e.Property(u => u.Email).HasMaxLength(200).IsRequired();
            e.Property(u => u.PasswordHash).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();

            e.HasOne(u => u.Role)
             .WithMany(r => r.Users)
             .HasForeignKey(u => u.RoleId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<City>(e =>
        {
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.PostalCode).HasMaxLength(10).IsRequired();
            e.HasData(
                new City { Id = 1, Name = "Zrenjanin", PostalCode = "23000", Zone = 1 },
                new City { Id = 2, Name = "Novi Sad", PostalCode = "21000", Zone = 1 },
                new City { Id = 3, Name = "Beograd", PostalCode = "11000", Zone = 2 },
                new City { Id = 4, Name = "Subotica", PostalCode = "24000", Zone = 2 },
                new City { Id = 5, Name = "Kragujevac", PostalCode = "34000", Zone = 3 },
                new City { Id = 6, Name = "Nis", PostalCode = "18000", Zone = 3 });
        });

        modelBuilder.Entity<Shipment>(e =>
        {
            e.Property(s => s.TrackingNumber).HasMaxLength(30).IsRequired();
            e.HasIndex(s => s.TrackingNumber).IsUnique();
            e.Property(s => s.RecipientName).HasMaxLength(150).IsRequired();
            e.Property(s => s.RecipientPhone).HasMaxLength(30).IsRequired();
            e.Property(s => s.RecipientAddress).HasMaxLength(250).IsRequired();
            e.Property(s => s.WeightKg).HasPrecision(8, 2);
            e.Property(s => s.Price).HasPrecision(10, 2);

            // Dva spoja ka tabeli Users (posiljalac i kurir) - Restrict sprecava cascade putanje
            e.HasOne(s => s.Sender)
             .WithMany(u => u.SentShipments)
             .HasForeignKey(s => s.SenderId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(s => s.Courier)
             .WithMany(u => u.AssignedShipments)
             .HasForeignKey(s => s.CourierId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(s => s.City)
             .WithMany(c => c.Shipments)
             .HasForeignKey(s => s.CityId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ShipmentStatusHistory>(e =>
        {
            e.Property(h => h.Note).HasMaxLength(500);

            e.HasOne(h => h.Shipment)
             .WithMany(s => s.StatusHistory)
             .HasForeignKey(h => h.ShipmentId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(h => h.ChangedByUser)
             .WithMany()
             .HasForeignKey(h => h.ChangedByUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
