using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Users.Entities;

namespace Sahmie.Infra.Sql.Command.Users.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.OwnsOne(p => p.FullName, buildAction: buildAction =>
            {
                buildAction.Property(p1 => p1.FirstName).HasMaxLength(FullName.MAX_LENGTH).HasColumnName(nameof(FullName.FirstName));
                buildAction.Property(p1 => p1.LastName).HasMaxLength(FullName.MAX_LENGTH).HasColumnName(nameof(FullName.LastName));
            });

            builder.OwnsOne(p => p.NationalCode, buildAction: builderAction =>
            {
                builderAction.HasIndex(p => p.Value).IsUnique();
                builderAction.Property(p1 => p1.Value).HasMaxLength(10).HasColumnName(nameof(NationalCode)).IsRequired();
            });

            builder.OwnsOne(p => p.MobileNo, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(Mobile.MAX_LENGTH).HasColumnName(nameof(Mobile)).IsRequired();
            });
        }
    }
}
