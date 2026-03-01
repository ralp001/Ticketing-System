using Microsoft.EntityFrameworkCore;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Data;

public sealed class TicketingDbContext : DbContext
{
    public TicketingDbContext(DbContextOptions<TicketingDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<TicketCategory> TicketCategories => Set<TicketCategory>();
    public DbSet<TicketSubCategory> TicketSubCategories => Set<TicketSubCategory>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();
    public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Apply configurations from the assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TicketingDbContext).Assembly);

        // 2. ENUM FIX: Store the Role as a String ("Support", "Customer") in the DB
        modelBuilder.Entity<User>()
            .Property(u => u.Role)
            .HasConversion<string>()
            .HasMaxLength(20);

        // 3. STATIC IDs (MIGRATION SAFE)
        var fixedDate = new DateTime(2025, 01, 01, 0, 0, 0, DateTimeKind.Utc);

        // User IDs
        var supportUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var customerUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        // Chain 1 IDs (Existing)
        var productId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var categoryId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        var subCategoryId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

        // Chain 2 IDs (Cyber Intelligence)
        var productId2 = Guid.Parse("a171001f-883b-30f3-0000-000000000000");
        var categoryId2 = Guid.Parse("11111111-2222-3333-4444-555555555555");
        var subCategoryId2 = Guid.Parse("11111111-2222-3333-4444-666666666666");

        // Chain 3 IDs (CyberRole Protection)
        var productId3 = Guid.Parse("3740c2e2-f256-4095-9c5d-3dd7eae3d885");
        var categoryId3 = Guid.Parse("b69559a3-3c50-4095-9c5d-3dd7eae3d885");
        var subCategoryId3 = Guid.Parse("a19ca6e8-39f3-610e-6e31-49d29304b22b");

        // 4. SEED USERS
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = supportUserId,
                UserEmail = "support@ticketing.com",
                //PasswordHash = "$2a$11$vdFQxa2pmwarUK8BucGgbula3rMlhjeBowTI08sfrd5ZVOr9UvaH2",
                Role = UserRole.Support,
                IsActive = true,
                CreatedAt = fixedDate
            },
            new User
            {
                Id = customerUserId,
                UserEmail = "customer@ticketing.com",
                //PasswordHash = "$2a$11$htaVtMMKhVoFsTfJMpEkEurEJIWQCycscJiCX1L5PD073JpvPMo76",
                Role = UserRole.Customer,
                IsActive = true,
                CreatedAt = fixedDate
            }
        );

        // 5. SEED PRODUCTS
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = productId, ProductName = "Cyber Role Defense", IsActive = true, CreatedAt = fixedDate },
            new Product { Id = productId2, ProductName = "Cyber Intelligence", IsActive = true, CreatedAt = fixedDate },
            new Product { Id = productId3, ProductName = "CyberRole Protection", IsActive = true, CreatedAt = fixedDate }
        );

        // 6. SEED CATEGORIES
        modelBuilder.Entity<TicketCategory>().HasData(
            new TicketCategory { Id = categoryId, ProductId = productId, CategoryName = "Security Incident", IsActive = true },
            new TicketCategory { Id = categoryId2, ProductId = productId2, CategoryName = "Data Leakage", IsActive = true },
            new TicketCategory { Id = categoryId3, ProductId = productId3, CategoryName = "Cyber bridge", IsActive = true }
        );

        // 7. SEED SUB-CATEGORIES
        modelBuilder.Entity<TicketSubCategory>().HasData(
            new TicketSubCategory { Id = subCategoryId, CategoryId = categoryId, SubCategoryName = "Unauthorized Access", IsActive = true },
            new TicketSubCategory { Id = subCategoryId2, CategoryId = categoryId2, SubCategoryName = "Confidentiality Breach", IsActive = true },
            new TicketSubCategory { Id = subCategoryId3, CategoryId = categoryId3, SubCategoryName = "password theft", IsActive = true }
        );
    }
}