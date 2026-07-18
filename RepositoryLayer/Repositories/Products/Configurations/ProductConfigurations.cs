using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Products.Configurations
{
    internal class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasIndex(e => new { e.CategoryId, e.Name }, "UQ_Products_Category_Name")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.HasOne(d => d.Category).WithMany(p => p.Products)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Products_Categories");
        }
    }
}
