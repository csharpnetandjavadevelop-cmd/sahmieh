using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Periods.Entities;

namespace Sahmie.Infra.Sql.Command.Periods.Configurations
{
    public class OrganSarfaslConfiguration : IEntityTypeConfiguration<OrganSarfasl>
    {
        public void Configure(EntityTypeBuilder<OrganSarfasl> builder)
        {  
            //builder.HasIndex(x => x.Description, "PK_Service_Description").IsUnique();
            builder.Property(p => p.ProvinceId).IsRequired();
            builder.Property(p => p.ManagerUserId).IsRequired();
            builder.Property(p => p.OrganId).IsRequired();
            builder.Property(p => p.SahmiehCount).IsRequired();
            builder.Property(p => p.SarfaslId).IsRequired();
        }
    }
}
