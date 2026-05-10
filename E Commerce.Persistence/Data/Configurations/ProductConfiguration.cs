using E_Commerce.Domain.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Persistence.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(X => X.Name)
                .HasMaxLength(100);

            builder.Property(X => X.Description)
               .HasMaxLength(500);

            builder.Property(X => X.PictureUrl)
               .HasMaxLength(200);

            builder.Property(X => X.Price)
               .HasPrecision(18, 2);

            builder.HasOne(x => x.ProductBrand)
                   .WithMany()
                   .HasForeignKey(x => x.BrandId);

            builder.HasOne(x => x.ProductType)
                .WithMany()
                .HasForeignKey(x => x.TypeId);
        }
    }
}
