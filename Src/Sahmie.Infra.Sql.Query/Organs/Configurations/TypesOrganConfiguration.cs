using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sahmie.Infra.Sql.Query.Organs.Entities;

namespace Sahmie.Infra.Sql.Query.Organs.Configurations
{
    public class TypesOrganConfiguration : IEntityTypeConfiguration<TypesOrgan>
    {
        public void Configure(EntityTypeBuilder<Entities.TypesOrgan> builder)
        {
            builder.HasIndex(e => e.Id, "PK_TypesOrganId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
