using Domain.Model.Afspraken;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AfspraakConfiguration : IEntityTypeConfiguration<Afspraak>
{
    public void Configure(EntityTypeBuilder<Afspraak> builder)
    {
        builder.HasKey(a => a.Id);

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

        // De relatie Afspraak -> Leerkracht (en de delete-rule) wordt in LeerkrachtConfiguration geconfigureerd.
        builder.HasOne(a => a.Vak)
            .WithMany()
            .HasForeignKey(a => a.VakId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
