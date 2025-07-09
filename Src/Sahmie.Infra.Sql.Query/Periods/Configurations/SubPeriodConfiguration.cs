using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.Periods.Entities;

namespace Sahmie.Infra.Sql.Query.Periods.Configurations
{
    public class SubPeriodConfiguration : IEntityTypeConfiguration<SubPeriod>
    {
        public void Configure(EntityTypeBuilder<Entities.SubPeriod> builder)
        {
            builder.HasIndex(e => e.Id, "PK_SubPeriodId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
