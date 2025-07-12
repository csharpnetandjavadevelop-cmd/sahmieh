using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Infra.Sql.Command.Periods.Configurations
{
    public class SubPeriodConfiguration : IEntityTypeConfiguration<SubPeriod>
    {
        public void Configure(EntityTypeBuilder<SubPeriod> builder)
        {
            //builder.HasIndex(x => new { x.TitleValue, x.Id }, "PK_SubPeriod_Title").IsUnique();
            builder.Property(p => p.FromDate).IsRequired();
            builder.Property(p => p.ToDate).IsRequired();
            builder.Property(p => p.PeriodId).IsRequired();
            //builder.Property(x => x.Title).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();
            //builder.Property(x => x.Description).HasConversion(x => x.Value, y => Description.FromString(y)).HasMaxLength(500).IsRequired();
            builder.HasMany(p => p.Sarfasls).WithOne();
            builder.OwnsOne(p => p.Title, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(500).HasColumnName(nameof(Title)).IsRequired();
            });
            builder.OwnsOne(p => p.Description, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(500).HasColumnName(nameof(Description)).IsRequired();
            });
        }
    }
}
