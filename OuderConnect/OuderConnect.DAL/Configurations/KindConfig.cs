using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OuderConnect.DAL.Configurations
{
    public class KindConfig : IEntityTypeConfiguration<Kind>
    {
        public void Configure(EntityTypeBuilder<Kind> builder)
        {
            builder.HasKey(k => k.Id);

            builder.Property(k => k.Naam)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(k => k.Klas)
                .IsRequired()
                .HasMaxLength(10);

            // De relatie Kind -> Ouder (en de delete-rule) wordt in OuderConfig geconfigureerd.
        }
    }
}
