using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoiceItems.Configurations
{
    public class SuspendedInvoiceItemConfigurations : IEntityTypeConfiguration<SuspendedInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<SuspendedInvoiceItem> builder)
        {
            builder.HasKey(e => e.ItemId);

            builder.HasIndex(e => e.SuspendedInvoiceId, "IX_SuspendedInvoiceItems_InvoiceId");

            builder.HasIndex(e => e.VariantId, "IX_SuspendedInvoiceItems_VariantId");

            builder.HasOne(e => e.SuspendedInvoice ).WithMany(e=>e.SuspendedInvoiceItems).HasForeignKey(e=>e.SuspendedInvoiceId);

            builder.Property(e => e.ProductNameSnapshot).HasMaxLength(150);
            builder.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.UnitPriceSnapshot).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.VariantNameSnapshot).HasMaxLength(100);
        }
    }
}
