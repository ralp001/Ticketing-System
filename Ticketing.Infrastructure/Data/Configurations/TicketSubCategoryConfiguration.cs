using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Data.Configurations;

public sealed class TicketSubCategoryConfiguration
    : IEntityTypeConfiguration<TicketSubCategory>
{
    public void Configure(EntityTypeBuilder<TicketSubCategory> builder)
    {
        builder.ToTable("TicketSubCategories");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SubCategoryName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CategoryId)
            .IsRequired();
        // Relationships
        builder.HasOne(x => x.Category)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.SubCategoryName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.IsActive).IsRequired();
    }
}
