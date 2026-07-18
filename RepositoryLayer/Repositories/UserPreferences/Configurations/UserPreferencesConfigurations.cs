using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.UserPreferences.Configurations
{
    internal class UserPreferencesConfigurations : IEntityTypeConfiguration<Entities.UserPreferences>
    {
        public void Configure(EntityTypeBuilder<Entities.UserPreferences> builder)
        {
            builder.Property(e => e.UserId)
                .ValueGeneratedNever();

            builder.HasOne(d => d.Person).WithOne(p => p.UserPreferences)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_UserPreferences_Users");
        }
    }
}
