using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Organs.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Entities;

namespace Sahmie.Infra.Sql.Command.SahmiehCerts.Configurations
{
    public class SahmieConfiguration : IEntityTypeConfiguration<SahmieCertificate>
    {
        public void Configure(EntityTypeBuilder<SahmieCertificate> builder)
        {
            builder.Property(x => x.FatherName).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();
            builder.OwnsOne(p => p.FullName, buildAction: buildAction =>
            {
                buildAction.Property(p1 => p1.FirstName).HasMaxLength(FullName.MAX_LENGTH).HasColumnName(nameof(FullName.FirstName));
                buildAction.Property(p1 => p1.LastName).HasMaxLength(FullName.MAX_LENGTH).HasColumnName(nameof(FullName.LastName));
            });
            //builder.Property(x => x.NationalCode).HasConversion(x => x.Value, y => NationalCode.FromString(y)).HasMaxLength(10).IsRequired();
            //builder.Property(x => x.PostalCode).HasConversion(x => x.Value, y => PostalCode.FromString(y)).HasMaxLength(PostalCode.MAX_LENGTH).IsRequired();
            //builder.Property(x => x.Mobile).HasConversion(x => x.Value, y => Mobile.FromString(y)).HasMaxLength(Mobile.MAX_LENGTH).IsRequired();

            builder.OwnsOne(p => p.Mobile, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(Mobile.MAX_LENGTH).HasColumnName(nameof(Mobile)).IsRequired();
            });
            builder.OwnsOne(p => p.PostalCode, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(PostalCode.MAX_LENGTH).HasColumnName(nameof(PostalCode)).IsRequired();
            });
            builder.OwnsOne(p => p.NationalCode, buildAction: builderAction =>
            {
                builderAction.HasIndex(p => p.Value)/*.IsUnique()*/;
                builderAction.Property(p1 => p1.Value).HasMaxLength(10).HasColumnName(nameof(NationalCode)).IsRequired();
            });
            //builder.Property(x => x.Iban).HasMaxLength(26).IsRequired();
            builder.OwnsOne(p => p.NationalCodeFollower, buildAction: builderAction =>
            {
                builderAction.Property(p1 => p1.Value).HasMaxLength(10).HasColumnName("NationalCodeFollower").IsRequired();
            });

            builder.HasIndex(e => e.InviteNo, "PK_InviteNo").IsUnique();
            builder.Property(p => p.InviteNo).HasColumnName("InviteNo").IsRequired();
            builder.Property(p => p.KarevanDetail).HasColumnName("KarevanDetail").HasMaxLength(25);
        }
    }
}
