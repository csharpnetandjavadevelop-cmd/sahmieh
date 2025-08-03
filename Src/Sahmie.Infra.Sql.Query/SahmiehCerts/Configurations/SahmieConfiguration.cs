using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.SahmiehCerts.Entities;

namespace Sahmie.Infra.Sql.Query.SahmiehCerts.Configurations
{
    public class OrganConfiguration : IEntityTypeConfiguration<Entities.Sahmie>
    {
        public void Configure(EntityTypeBuilder<Entities.Sahmie> builder)
        {
            builder.HasIndex(e => e.Id, "PK_SahmieId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);

            builder.HasIndex(e => e.InviteNo, "PK_InviteNo").IsUnique();
        }
    }
}
