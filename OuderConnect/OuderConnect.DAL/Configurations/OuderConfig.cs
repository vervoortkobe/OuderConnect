using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OuderConnect.DAL.Configurations
{
    public class OuderConfig : IEntityTypeConfiguration<Ouder>
    {
        public void Configure(EntityTypeBuilder<Ouder> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Naam)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(o => o.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(o => o.TelefoonNummer)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(o => o.Voorkeur)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasMany(o => o.Kinds)
                .WithOne(k => k.Ouder)
                .HasForeignKey(k => k.OuderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}