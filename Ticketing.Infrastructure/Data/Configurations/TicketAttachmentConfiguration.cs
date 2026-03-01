using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Data.Configurations;

public sealed class TicketAttachmentConfiguration
    : IEntityTypeConfiguration<TicketAttachment>
{
    public void Configure(EntityTypeBuilder<TicketAttachment> builder)
    {
        builder.ToTable("TicketAttachments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AttachmentFileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.AttachmentContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.AttachmentStoragePath)
            .IsRequired();

        builder.Property(x => x.UploadedAt)
            .IsRequired();

        builder.Property(x => x.TicketId)
            .IsRequired();
    }
}
