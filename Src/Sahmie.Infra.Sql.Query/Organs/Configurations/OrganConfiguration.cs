using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.Organs.Entities;

namespace Sahmie.Infra.Sql.Query.Organs.Configurations
{
    public class OrganConfiguration : IEntityTypeConfiguration<Organ>
    {
        public void Configure(EntityTypeBuilder<Entities.Organ> builder)
        {
            builder.HasIndex(e => e.Id, "PK_UserId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
