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
    internal class ReturnedInvoiceConfigurations : IEntityTypeConfiguration<ReturnedInvoice>
    {
        public void Configure(EntityTypeBuilder<ReturnedInvoice> builder)
        {
            builder.HasKey(e => e.ReturnedInvoiceId).HasName("PK_Returns");

            builder.Property(e => e.Reason).HasMaxLength(500);
            builder.Property(e => e.ReturnDate).HasDefaultValueSql("(sysutcdatetime())");
            builder.Property(e => e.Status).HasDefaultValue((byte)1);
            builder.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");
        }
    }
}
