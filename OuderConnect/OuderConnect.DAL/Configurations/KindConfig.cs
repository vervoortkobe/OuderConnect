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

            builder.HasOne(k => k.Ouder)
                .WithMany(o => o.Kinds)
                .HasForeignKey(k => k.OuderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(k => k.Afspraken)
                .WithOne(a => a.Kind)
                .HasForeignKey(a => a.KindId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}