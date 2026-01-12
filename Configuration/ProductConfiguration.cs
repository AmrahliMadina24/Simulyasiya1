using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SixteenClothingMAP201.Models;

namespace SixteenClothingMAP201.Configuration
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p=>p.Name).IsRequired().HasMaxLength(128);
            builder.Property(p => p.Price).IsRequired().HasPrecision(10, 2);
            builder.Property(p=>p.Description).IsRequired().HasMaxLength(128);
        }
    }
}
