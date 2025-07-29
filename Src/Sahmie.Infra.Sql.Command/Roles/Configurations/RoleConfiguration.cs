using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.Roles.Entities;

namespace Sahmie.Infra.Sql.Command.Roles.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.OwnsOne(p => p.Name, buildAction: builderAction =>
            {
                
                builderAction.Property(p1 => p1.Value).HasMaxLength(500).HasColumnName(nameof(Title)).IsRequired();
            });
            builder.OwnsOne(p => p.Description, buildAction: builderAction =>
            {
                builderAction.HasIndex(x => x.Value).IsUnique();
                builderAction.Property(p1 => p1.Value).HasMaxLength(500).HasColumnName(nameof(Description)).IsRequired();
            });
        }
    }
}
