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
            builder.HasIndex(x => new { x.Title, x.Id }, "PK_TypesOrgan_Title").IsUnique();
            builder.HasIndex(x => x.Description, "PK_TypesOrgan_Description").IsUnique();
            builder.Property(x => x.Title).HasConversion(x => x.Value, y => Title.FromString(y)).HasMaxLength(500).IsRequired();
            builder.Property(x => x.Description).HasConversion(x => x.Value, y => Description.FromString(y)).HasMaxLength(500).IsRequired();
            //builder.HasMany(p => p.).WithOne();//.OnDelete(DeleteBehavior.Cascade);
        }
    }
}
