using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RepositoryLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositoryLayer.CashSessions.Configurations
{
    internal class CashSessionConfigurations : IEntityTypeConfiguration<CashSession>
    {
        public void Configure(EntityTypeBuilder<CashSession> builder)
        {
            builder.HasOne(d => d.Person)
                .WithMany(p => p.CashSessions)
                .OnDelete(DeleteBehavior.NoAction)
                .HasConstraintName("FK_CashSessions_User");

            builder.HasOne(d => d.ReviewedByNavigation)
                .WithMany()
                .HasConstraintName("FK_CashSessions_ReviewedBy");

        }
    }
}
