using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.Periods.Entities;

namespace Sahmie.Infra.Sql.Query.Periods.Configurations
{
    public class SarfaslConfiguration : IEntityTypeConfiguration<Sarfasl>
    {
        public void Configure(EntityTypeBuilder<Entities.Sarfasl> builder)
        {
            builder.HasIndex(e => e.Id, "PK_SarfaslId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
