using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Users.Configurations
{
    internal class UserConfigurations : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users"); 

            builder.HasIndex(e => e.UserName, "UQ_Users_UserName")
                .IsUnique()
                .HasFilter("([Status]<>(3))");

            builder.HasMany(e => e.Invoices).WithOne(e=>e.User);
        }
    }
}
