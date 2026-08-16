using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.AuditLogs.Configurations
{
    internal class ReturnedInvoiceItemConfigurations : IEntityTypeConfiguration<ReturnedInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<ReturnedInvoiceItem> builder)
        {
            builder.HasKey(e => e.ItemId).HasName("PK_ReturnItems");

            builder.Property(e => e.LineTotal).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.UnitPriceSnapshot).HasColumnType("decimal(18, 2)");
        }
    }
}
