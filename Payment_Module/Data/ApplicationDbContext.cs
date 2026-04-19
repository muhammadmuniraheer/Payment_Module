using Payment_Module.Domain.Entities;
using Payment_Module.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Payment_Module.Data
{
    /// <summary>
    /// Main database context for the Flexischools Ordering API
    /// This class manages all database operations and entity configurations
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet properties represent database tables
        public DbSet<Parent> Parents { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Canteen> Canteens { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; }

        /// <summary>
        /// Configure entity relationships, constraints, and seed data
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== PARENT CONFIGURATION =====
            modelBuilder.Entity<Parent>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Email).IsRequired().HasMaxLength(255);
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.WalletBalance).HasColumnType("decimal(18,2)");

                // Index for faster email lookups
                entity.HasIndex(p => p.Email);
            });

            // ===== STUDENT CONFIGURATION =====
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(200);
                entity.Property(s => s.Allergens).HasMaxLength(500);

                // One Parent can have many Students
                entity.HasOne(s => s.Parent)
                      .WithMany(p => p.Students)
                      .HasForeignKey(s => s.ParentId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deleting parent if students exist
            });

            // ===== CANTEEN CONFIGURATION =====
            modelBuilder.Entity<Canteen>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(200);
                entity.Property(c => c.CutOffTime).IsRequired();
            });

            // ===== MENU ITEM CONFIGURATION =====
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(200);
                entity.Property(m => m.Price).HasColumnType("decimal(18,2)");
                entity.Property(m => m.Allergens).HasMaxLength(500);

                // One Canteen can have many MenuItems
                entity.HasOne(m => m.Canteen)
                      .WithMany(c => c.MenuItems)
                      .HasForeignKey(m => m.CanteenId)
                      .OnDelete(DeleteBehavior.Cascade); // Delete menu items if canteen is deleted
            });

            // ===== ORDER CONFIGURATION =====
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
                entity.Property(o => o.Status).IsRequired();
                entity.Property(o => o.FulfilmentDate).IsRequired();
                entity.Property(o => o.CreatedAt).IsRequired();

                // Relationships
                entity.HasOne(o => o.Parent)
                      .WithMany(p => p.Orders)
                      .HasForeignKey(o => o.ParentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Student)
                      .WithMany(s => s.Orders)
                      .HasForeignKey(o => o.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(o => o.Canteen)
                      .WithMany(c => c.Orders)
                      .HasForeignKey(o => o.CanteenId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Indexes for common queries
                entity.HasIndex(o => o.ParentId);
                entity.HasIndex(o => o.StudentId);
                entity.HasIndex(o => o.CreatedAt);
            });

            // ===== ORDER ITEM CONFIGURATION =====
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.Quantity).IsRequired();
                entity.Property(oi => oi.UnitPrice).HasColumnType("decimal(18,2)");

                // Relationships
                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade); // Delete order items if order is deleted

                entity.HasOne(oi => oi.MenuItem)
                      .WithMany(m => m.OrderItems)
                      .HasForeignKey(oi => oi.MenuItemId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== IDEMPOTENCY RECORD CONFIGURATION =====
            modelBuilder.Entity<IdempotencyRecord>(entity =>
            {
                entity.HasKey(ir => ir.Id);
                entity.Property(ir => ir.IdempotencyKey).IsRequired().HasMaxLength(255);
                entity.Property(ir => ir.CreatedAt).IsRequired();
                entity.Property(ir => ir.ExpiresAt).IsRequired();

                // Unique index on IdempotencyKey for fast lookups and uniqueness
                entity.HasIndex(ir => ir.IdempotencyKey).IsUnique();

                // Index on ExpiresAt for cleanup queries
                entity.HasIndex(ir => ir.ExpiresAt);

                // Relationship
                entity.HasOne(ir => ir.Order)
                      .WithMany()
                      .HasForeignKey(ir => ir.OrderId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== SEED DATA =====
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Seeds initial data for testing
        /// This creates 1 Parent, 1 Student, 1 Canteen, and several MenuItems
        /// </summary>
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Parent
            modelBuilder.Entity<Parent>().HasData(
                new Parent
                {
                    Id = 1,
                    Email = "john.doe@example.com",
                    Name = "John Doe",
                    WalletBalance = 100.00m
                }
            );

            // Seed Student (linked to Parent)
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    Name = "Jane Doe",
                    ParentId = 1,
                    Allergens = "nuts" // Jane is allergic to nuts
                }
            );

            // Seed Canteen
            modelBuilder.Entity<Canteen>().HasData(
                new Canteen
                {
                    Id = 1,
                    Name = "Main Campus Canteen",
                    CutOffTime = new TimeSpan(9, 30, 0) // 9:30 AM cut-off
                }
            );

            // Seed Menu Items
            modelBuilder.Entity<MenuItem>().HasData(
                new MenuItem
                {
                    Id = 1,
                    CanteenId = 1,
                    Name = "Chicken Sandwich",
                    Price = 5.50m,
                    DailyStock = 50,
                    Allergens = "gluten,dairy"
                },
                new MenuItem
                {
                    Id = 2,
                    CanteenId = 1,
                    Name = "Peanut Butter Cookie",
                    Price = 2.00m,
                    DailyStock = 100,
                    Allergens = "nuts,gluten"
                },
                new MenuItem
                {
                    Id = 3,
                    CanteenId = 1,
                    Name = "Apple Juice",
                    Price = 3.00m,
                    DailyStock = 75,
                    Allergens = null // No allergens
                },
                new MenuItem
                {
                    Id = 4,
                    CanteenId = 1,
                    Name = "Vegetarian Wrap",
                    Price = 6.00m,
                    DailyStock = 30,
                    Allergens = "gluten"
                },
                new MenuItem
                {
                    Id = 5,
                    CanteenId = 1,
                    Name = "Fruit Salad",
                    Price = 4.50m,
                    DailyStock = null, // Unlimited stock
                    Allergens = null
                }
            );
        }
    }
}
