using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.QuickAccessGroups.Configurations
{
    internal class QuickAccessGroupConfigurations : IEntityTypeConfiguration<QuickAccessGroup>
    {
        public void Configure(EntityTypeBuilder<QuickAccessGroup> builder)
        {
            builder.HasOne(d => d.Person)
                .WithMany(p => p.QuickAccessGroups)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_QuickAccessGroups_Users");
        }
    }
}
