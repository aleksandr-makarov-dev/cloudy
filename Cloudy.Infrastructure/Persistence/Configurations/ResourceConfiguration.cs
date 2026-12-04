using Cloudy.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cloudy.Infrastructure.Persistence.Configurations;

internal class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        builder.ToTable("Resources");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key)
            .HasMaxLength(256);

        builder.Property(x => x.Name)
            .HasMaxLength(256);

        builder.Property(x => x.MimeType)
            .HasMaxLength(128);
    }
}