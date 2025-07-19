using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.Periods.Entities;

namespace Sahmie.Infra.Sql.Query.Periods.Configurations
{
    public class PeriodConfiguration : IEntityTypeConfiguration<Period>
    {
        public void Configure(EntityTypeBuilder<Entities.Period> builder)
        {
            builder.HasIndex(e => e.Id, "PK_PeriodId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Ignore(p => p.TypeString);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
