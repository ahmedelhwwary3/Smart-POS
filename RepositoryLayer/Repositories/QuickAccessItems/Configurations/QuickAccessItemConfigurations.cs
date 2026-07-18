using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.QuickAccessItems.Configurations
{
    internal class QuickAccessItemConfigurations : IEntityTypeConfiguration<QuickAccessItem>
    {
        public void Configure(EntityTypeBuilder<QuickAccessItem> builder)
        {
            builder.HasOne(d => d.Group)
                .WithMany(p => p.QuickAccessItems)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_QuickAccessItems_Groups");

            builder.HasOne(d => d.Variant)
                .WithMany(p => p.QuickAccessItems)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_QuickAccessItems_Variants");
        }
    }
}
