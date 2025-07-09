using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.Periods.Entities;

namespace Sahmie.Infra.Sql.Query.Periods.Configurations
{
    public class OrganSarfaslConfiguration : IEntityTypeConfiguration<OrganSarfasl>
    {
        public void Configure(EntityTypeBuilder<Entities.OrganSarfasl> builder)
        {
            builder.HasIndex(e => e.Id, "PK_OrganSarfaslId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
