using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.SuspendedInvoices.Configurations
{
    public class SuspendedInvoiceConfigurations : IEntityTypeConfiguration<SuspendedInvoice>
    {
        public void Configure(EntityTypeBuilder<SuspendedInvoice> builder)
        {
            builder.HasKey(e => e.SuspendedInvoiceId);

            builder.HasOne(e => e.Customer ).WithMany(e=>e.SuspendedInvoices).HasForeignKey(i=>i.CustomerId).HasConstraintName("FK_SuspendedInvoices_Customers");

            builder.HasOne(e => e.CashSession).WithMany(e => e.SuspendedInvoices).HasForeignKey(e => e.SessionId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.User).WithMany(e => e.SuspendedInvoices).HasConstraintName("FK_SuspendedInvoices_Users");

            builder.HasIndex(e => e.SessionId, "IX_SuspendedInvoices_SessionId");

            builder.HasIndex(e => e.SuspendedAt, "IX_SuspendedInvoices_SuspendedAt").IsDescending();

            builder.HasIndex(e => e.UserId, "IX_SuspendedInvoices_UserId"); 

         

            builder.Property(e => e.CustomerAddressSnapshot).HasMaxLength(300);
            builder.Property(e => e.CustomerNameSnapshot).HasMaxLength(100);
            builder.Property(e => e.CustomerPhoneSnapshot)
                .HasMaxLength(20)
                .IsUnicode(false);

            builder.Property(e => e.DeliveryFee).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.DiscountAmount).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.SubTotal).HasColumnType("decimal(18, 2)");
            builder.Property(e => e.Total).HasColumnType("decimal(18, 2)");
        }
    }
}
