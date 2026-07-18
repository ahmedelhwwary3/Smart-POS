using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.InventorySessionItems.Configurations
{
    internal class InventorySessionItemConfigurations : IEntityTypeConfiguration<InventorySessionItem>
    {
        public void Configure(EntityTypeBuilder<InventorySessionItem> builder)
        {
            builder.HasOne(d => d.InventorySession)
                .WithMany(p => p.InventorySessionItems)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_InventorySessionItems_Session");

            builder.HasOne(d => d.Variant)
                .WithMany(p => p.InventorySessionItems)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_InventorySessionItems_Variant");
        }
    }
}
