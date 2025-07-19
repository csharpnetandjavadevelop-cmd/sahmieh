using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders; 
using Sahmie.Infra.Sql.Query.Roles.Entities;
using Sahmie.Infra.Sql.Query.Users.Entities;

namespace Sahmie.Infra.Sql.Query.Users.Configurations
{
    public class UserInRoleConfiguration : IEntityTypeConfiguration<UserInRole>
    {
        public void Configure(EntityTypeBuilder<UserInRole> builder)
        {
            builder.HasIndex(e => e.Id, "PK_UserInRoleId").IsUnique();

            builder.HasKey(e => e.Id);

            builder.Property(c => c.BusinessId).IsRequired();
            builder.Property(c => c.CreatedByUserId).IsRequired(false).HasMaxLength(100);
            builder.Property(c => c.ModifiedByUserId).IsRequired(false).HasMaxLength(100);
        }
    }
}
