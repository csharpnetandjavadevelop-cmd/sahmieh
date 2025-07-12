using Maad.Core.Domain.Toolkits.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahmie.Core.Domain.Organs.Entities;

namespace Sahmie.Infra.Sql.Command.Organs.Configurations
{
    public class TypesOrganConfiguration : IEntityTypeConfiguration<TypesOrgan>
    {
        public void Configure(EntityTypeBuilder<TypesOrgan> builder)
        { 
            //builder.HasIndex(x => new { x.TitleValue, x.Id }, "PK_TypesOrgan_Title").IsUnique();
            
            //builder.Property(x => x.Title).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();
            //builder.Property(x => x.Description).HasConversion(x => x.Value, y => Description.FromString(y)).HasMaxLength(500).IsRequired();
            //builder.HasMany(p => p.).WithOne();//.OnDelete(DeleteBehavior.Cascade);
            builder.OwnsOne(p => p.Title, buildAction: builderAction =>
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
