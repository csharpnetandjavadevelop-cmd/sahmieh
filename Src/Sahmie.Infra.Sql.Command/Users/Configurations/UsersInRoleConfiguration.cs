using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Users.Entities;

namespace Sahmie.Infra.Sql.Command.Users.Configurations
{
    public class UsersInRoleConfiguration : IEntityTypeConfiguration<UsersInRole>
    {
        public void Configure(EntityTypeBuilder<UsersInRole> builder)
        {
            builder.Property(p1 => p1.UserId).IsRequired();
            builder.Property(p1 => p1.RoleId).IsRequired();
        }
    }
}
