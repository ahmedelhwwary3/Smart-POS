using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.InvoiceItems.Configurations
{
    internal class InvoiceItemConfigurations : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {
            builder.HasOne(d => d.Invoice)
                .WithMany(p => p.InvoiceItems)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_InvoiceItems_Invoices");

            builder.HasOne(d => d.Variant)
                .WithMany(p => p.InvoiceItems)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_InvoiceItems_ProductVariants");
        }
    }
}
