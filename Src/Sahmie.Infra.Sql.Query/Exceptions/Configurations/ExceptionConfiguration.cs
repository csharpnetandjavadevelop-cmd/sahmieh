using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Infra.Sql.Query.Organs.Entities;
namespace Sahmie.Infra.Sql.Query.Exceptions.Configurations
{
    public class ExceptionConfiguration : IEntityTypeConfiguration<Entities.Exception>
    {
        public void Configure(EntityTypeBuilder<Entities.Exception> builder)
        {
            builder.HasIndex(e => e.Id, "PK_ExceptionId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
