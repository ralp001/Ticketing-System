using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Data.Configurations;

public sealed class TicketCategoryConfiguration
    : IEntityTypeConfiguration<TicketCategory>
{
    public void Configure(EntityTypeBuilder<TicketCategory> builder)
    {
        builder.ToTable("TicketCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CategoryName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.ProductId)
            .IsRequired();
        // Relationships
        builder.HasOne(x => x.Product)
            .WithMany(p => p.Categories)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade); // Prevents orphan categories

        builder.Property(x => x.CategoryName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.IsActive).IsRequired();
    }
}
