using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Invoices.Configurations
{
    internal class InvoiceConfigurations : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasOne(d => d.User)
                .WithMany()
                .HasConstraintName("FK_Invoices_Users");
             
            builder.HasOne(d => d.Customer)
                .WithMany(e=>e.Invoices)
                .HasConstraintName("FK_Invoices_Customers");

            builder.HasOne(d => d.Session)
                .WithMany(p => p.Invoices)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Invoices_CashSessions");
        }
    }
}
