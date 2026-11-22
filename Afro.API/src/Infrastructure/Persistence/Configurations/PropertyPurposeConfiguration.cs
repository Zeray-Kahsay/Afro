using Afro.API.src.Infrastructure.Seed;
using Afro.API.src.Modules.Listings.Domain;
using Microsoft.EntityFrameworkCore;

namespace Afro.API.src.Infrastructure.Persistence.Configurations;

public sealed class PropertyPurposeConfiguration : IEntityTypeConfiguration<PropertyPurpose>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<PropertyPurpose> builder)
    {
       builder.ToTable("PropertyPurposes");

       builder.HasKey(x => x.Id);

       builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(50);

       builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

       builder.Property(x => x.Description)
            .HasMaxLength(500);
        
        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .IsRequired();
        
        builder.HasIndex(x => x.Code)
            .IsUnique();
        
        builder.HasIndex(x => new
        {
            x.IsActive,
            x.DisplayOrder
        });

        builder.HasData(PropertyPurposeSeedData.All);
    }
}
