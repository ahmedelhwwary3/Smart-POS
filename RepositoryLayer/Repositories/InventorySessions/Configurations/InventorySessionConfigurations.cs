using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.InventorySessions.Configurations
{
    internal class InventorySessionConfigurations : IEntityTypeConfiguration<InventorySession>
    {
        public void Configure(EntityTypeBuilder<InventorySession> builder)
        {
            builder.HasOne(d => d.ReviewedByNavigation)
                .WithMany(p => p.InventorySessions)
                .HasConstraintName("FK_InventorySessions_ReviewedBy");

            builder.HasOne(d => d.Session)
                .WithOne(p => p.InventorySession)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_InventorySessions_CashSessions");
        }
    }
}
