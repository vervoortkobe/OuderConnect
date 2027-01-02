using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OuderConnect.DAL.Configurations
{
    public class AfspraakConfig : IEntityTypeConfiguration<Afspraak>
    {
        public void Configure(EntityTypeBuilder<Afspraak> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.LeerkrachtNaam)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Onderwerp)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Modus)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.Locatie)
                .IsRequired()
                .HasMaxLength(200);

            builder.HasOne(a => a.Kind)
                .WithMany(k => k.Afspraken)
                .HasForeignKey(a => a.KindId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
