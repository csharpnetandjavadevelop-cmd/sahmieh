using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Infra.Sql.Command.Exceptions.Configurations
{
    public class ExceptionConfiguration : IEntityTypeConfiguration<Core.Domain.Exceptions.Entities.Exception>
    {
        public void Configure(EntityTypeBuilder<Core.Domain.Exceptions.Entities.Exception> builder)
        {

            //builder.Property(x => x.Description).HasConversion(x => x.Value, y => Description.FromString(y)).HasMaxLength(500).IsRequired();
            //builder.HasMany(p => p.).WithOne();//.OnDelete(DeleteBehavior.Cascade);

            //builder.HasIndex(x => new { x.TitleValue, x.Id }, "PK_Organ_Title").IsUnique();

            builder.OwnsOne(p => p.FullName, buildAction: buildAction =>
            {
                buildAction.Property(p1 => p1.FirstName).HasMaxLength(FullName.MAX_LENGTH).HasColumnName(nameof(FullName.FirstName));
                buildAction.Property(p1 => p1.LastName).HasMaxLength(FullName.MAX_LENGTH).HasColumnName(nameof(FullName.LastName));
            });
            
            builder.Property(x => x.FatherName).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();

            builder.OwnsOne(p => p.NationalCode, buildAction: builderAction =>
            {
                builderAction.HasIndex(p => p.Value)/*.IsUnique()*/;
                builderAction.Property(p1 => p1.Value).HasMaxLength(10).HasColumnName(nameof(NationalCode)).IsRequired();
            });

            builder.OwnsOne(p => p.Description, buildAction: builderAction =>
            {
                builderAction.HasIndex(x => x.Value)/*.IsUnique()*/;
                builderAction.Property(p1 => p1.Value).HasMaxLength(500).HasColumnName(nameof(Description)).IsRequired();
            });
        }
    }
}
