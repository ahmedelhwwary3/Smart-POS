using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryLayer.Enums;

namespace RepositoryLayer.Repositories.Categories.Configurations
{
    internal class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasIndex(e => e.Name, "UQ_Categories_Name")
                 .IsUnique()
                 .HasFilter("([Status]<>(3))");

            builder.HasQueryFilter(e=>e.Status!= enRecordStatus.Deleted);
        }
    }
}
