using Microsoft.EntityFrameworkCore;
using RecruitmentERP.Domain.Entities;
using RecruitmentERP.Domain.Enums;

namespace RecruitmentERP.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<ForeignOffice> ForeignOffices { get; set; }
    public DbSet<RecruitmentOrder> RecruitmentOrders { get; set; }
    public DbSet<OrderStatusLog> OrderStatusLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Mobile).IsRequired().HasMaxLength(20);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);
            entity.Property(e => e.RegisteredAt).IsRequired();

            entity.HasMany(e => e.Orders)
                .WithOne(e => e.Customer)
                .HasForeignKey(e => e.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.Role).IsRequired();

            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasMany(e => e.AssignedOrders)
                .WithOne(e => e.AssignedUser)
                .HasForeignKey(e => e.AssignedUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ForeignOffice configuration
        modelBuilder.Entity<ForeignOffice>(entity =>
        {
            entity.ToTable("ForeignOffices");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ContactInfo).HasMaxLength(500);

            entity.HasMany(e => e.Orders)
                .WithOne(e => e.ForeignOffice)
                .HasForeignKey(e => e.ForeignOfficeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // RecruitmentOrder configuration
        modelBuilder.Entity<RecruitmentOrder>(entity =>
        {
            entity.ToTable("RecruitmentOrders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Nationality).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Occupation).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(1000);

            entity.HasIndex(e => e.OrderNumber).IsUnique();

            entity.HasMany(e => e.StatusLogs)
                .WithOne(e => e.Order)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderStatusLog configuration
        modelBuilder.Entity<OrderStatusLog>(entity =>
        {
            entity.ToTable("OrderStatusLogs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OldStatus).IsRequired();
            entity.Property(e => e.NewStatus).IsRequired();
            entity.Property(e => e.ChangedAt).IsRequired();

            entity.HasOne(e => e.ChangedByUser)
                .WithMany()
                .HasForeignKey(e => e.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Users
        modelBuilder.Entity<User>().HasData(
            new { Id = 1, Name = "Admin User", Email = "admin@syralamal.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = UserRole.Admin },
            new { Id = 2, Name = "أحمد", Email = "ahmad@syralamal.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("ahmad123"), Role = UserRole.Sales },
            new { Id = 3, Name = "خالد", Email = "khaled@syralamal.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("khaled123"), Role = UserRole.Sales },
            new { Id = 4, Name = "شهد", Email = "shahd@syralamal.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("shahd123"), Role = UserRole.Operations }
        );

        // Seed Foreign Offices
        modelBuilder.Entity<ForeignOffice>().HasData(
            new { Id = 1, Name = "مكتب A", Country = "إثيوبيا", ContactInfo = "+251-xxx-xxxx" },
            new { Id = 2, Name = "مكتب B", Country = "الفلبين", ContactInfo = "+63-xxx-xxxx" },
            new { Id = 3, Name = "مكتب C", Country = "بنغلاديش", ContactInfo = "+880-xxx-xxxx" }
        );

        // Seed Customers
        modelBuilder.Entity<Customer>().HasData(
            new { Id = 1, Name = "أحمد محمد", Mobile = "0501234567", City = "الرياض", RegisteredAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc) },
            new { Id = 2, Name = "خالد عبدالله", Mobile = "0557654321", City = "جدة", RegisteredAt = new DateTime(2024, 2, 10, 0, 0, 0, DateTimeKind.Utc) }
        );

        // Seed RecruitmentOrders
        modelBuilder.Entity<RecruitmentOrder>().HasData(
            new 
            { 
                Id = 1, 
                OrderNumber = "1001", 
                CustomerId = 1, 
                Nationality = "إثيوبيا", 
                Occupation = "عاملة منزلية", 
                Status = OrderStatus.Processing, 
                AssignedUserId = 2, 
                ForeignOfficeId = (int?)1, 
                Notes = "",
                CreatedAt = new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new 
            { 
                Id = 2, 
                OrderNumber = "1002", 
                CustomerId = 2, 
                Nationality = "الفلبين", 
                Occupation = "عاملة منزلية", 
                Status = OrderStatus.Contracted, 
                AssignedUserId = 3, 
                ForeignOfficeId = (int?)2, 
                Notes = "",
                CreatedAt = new DateTime(2024, 3, 5, 0, 0, 0, DateTimeKind.Utc)
            },
            new 
            { 
                Id = 3, 
                OrderNumber = "1003", 
                CustomerId = 1, 
                Nationality = "بنغلاديش", 
                Occupation = "سائق خاص", 
                Status = OrderStatus.FlightBooked, 
                AssignedUserId = 4, 
                ForeignOfficeId = (int?)3, 
                Notes = "",
                CreatedAt = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
