using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.AuditLogs.Configurations
{
    internal class AuditLogConfigurations : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.HasOne(d => d.CreatedByUser)
                .WithMany(p => p.CreatedAuditLogs)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_AuditLogs_CreatedByUser");

            builder.HasOne(d => d.ReviewedByUser)
               .WithMany(p => p.ReviewedAuditLogs)
               .OnDelete(DeleteBehavior.NoAction)
               .HasConstraintName("FK_AuditLogs_ReviewedByUser");
        }
    }
}
