using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Invoices.Configurations
{
    internal class InvoiceConfigurations : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasOne(d => d.Person)
                .WithMany(p => p.Invoices)
                .HasConstraintName("FK_Invoices_People");

            builder.HasOne(d => d.Session)
                .WithMany(p => p.Invoices)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_Invoices_CashSessions");
        }
    }
}
