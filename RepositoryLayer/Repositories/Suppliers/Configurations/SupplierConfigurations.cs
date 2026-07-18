using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.Suppliers.Configurations
{
    public class SupplierConfigurations:IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier>builder)
        {
            builder.HasKey(e => e.Id).HasName("PK__Supplier__3214EC07D9F32DD4");

            builder.Property(e => e.Id).ValueGeneratedNever();
        }
    }
}
