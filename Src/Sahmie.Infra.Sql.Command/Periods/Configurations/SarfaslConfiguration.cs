using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Infra.Sql.Command.Periods.Configurations
{
    public class SarfaslConfiguration : IEntityTypeConfiguration<Sarfasl>
    {
        public void Configure(EntityTypeBuilder<Sarfasl> builder)
        { 
            //builder.HasIndex(x => new { x.TitleValue, x.Id }, "PK_Sarfasl_Title").IsUnique();
            //builder.Property(p => p.KargroupId).IsRequired();
            builder.Property(p => p.ManagerUserId).IsRequired();
            builder.Property(p => p.NotDispatchYears).IsRequired();
            builder.Property(p => p.OrganId).IsRequired();
            builder.Property(p => p.SahmiehCount).IsRequired();
            builder.Property(p => p.SubPeriodId).IsRequired();
            builder.Property(p => p.TypeRegistry).IsRequired();
            //builder.Property(x => x.Title).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();
            builder.HasMany(p => p.OrganSarfasls).WithOne();
            builder.OwnsOne(p => p.Title, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(500).HasColumnName(nameof(Title)).IsRequired();
            });
        }
    }
}
