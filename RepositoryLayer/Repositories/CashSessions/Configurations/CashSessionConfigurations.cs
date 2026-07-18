using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.Repositories.CashSessions.Configurations
{
    internal class CashSessionConfigurations : IEntityTypeConfiguration<CashSession>
    {
        public void Configure(EntityTypeBuilder<CashSession> builder)
        {
            builder.HasOne(d => d.User)
                .WithMany(p => p.CashSessions)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_CashSessions_User");

            builder.HasOne(d => d.ReviewedByUser)
                .WithMany()
                .HasConstraintName("FK_CashSessions_ReviewedByUser");

        }
    }
}
