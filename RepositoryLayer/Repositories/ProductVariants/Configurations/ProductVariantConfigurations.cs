using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.ProductVariants.Configurations
{
    internal class ProductVariantConfigurations : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasIndex(e => e.Barcode, "UQ_ProductVariants_Barcode")
                .IsUnique()
                .HasFilter("([Barcode] IS NOT NULL)");

            builder.HasIndex(e => new { e.ProductId, e.Name }, "UQ_ProductVariants_Product_Name")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.HasOne(d => d.Product)
                .WithMany(p => p.ProductVariants)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_ProductVariants_Products");
        }
    }
}
