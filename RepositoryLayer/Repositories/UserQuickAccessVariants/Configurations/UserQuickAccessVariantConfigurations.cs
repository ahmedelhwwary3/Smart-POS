using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.UserQuickAccessItems.Configurations
{
    internal class UserQuickAccessVariantConfigurations : IEntityTypeConfiguration<UserQuickAccessVariant>
    {
        public void Configure(EntityTypeBuilder<UserQuickAccessVariant> builder)
        {

            builder.Property(e=>e.Id)
                .UseIdentityColumn(); 
        }
    }
}
