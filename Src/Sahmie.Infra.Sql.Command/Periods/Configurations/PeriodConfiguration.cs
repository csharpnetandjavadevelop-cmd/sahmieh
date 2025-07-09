using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Infra.Sql.Command.Periods.Configurations
{
    public class PeriodConfiguration : IEntityTypeConfiguration<Period>
    {
        public void Configure(EntityTypeBuilder<Period> builder)
        { 
            builder.HasIndex(x => new { x.Title, x.Id }, "PK_Period_Title").IsUnique();
            builder.Property(p => p.FromDate).IsRequired();
            builder.Property(p => p.ToDate).IsRequired();
            builder.Property(p => p.Type).IsRequired();
            builder.Property(x => x.Title).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();
            builder.HasMany(p => p.SubPeriods).WithOne(); 
        }
    }
}
