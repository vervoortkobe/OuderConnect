using Domain.Model.Leerkrachten;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class LeerkrachtConfiguration : IEntityTypeConfiguration<Leerkracht>
{
    public void Configure(EntityTypeBuilder<Leerkracht> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Naam)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(l => l.Email)
            .IsUnique();

        builder.Property(l => l.Klas)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(l => l.Lokaal)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(l => l.FotoUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(l => l.TeamsUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasMany(l => l.Afspraken)
            .WithOne(a => a.Leerkracht)
            .HasForeignKey(a => a.LeerkrachtId)
            .OnDelete(DeleteBehavior.Restrict);

        // De veel-op-veel-relatie Leerkracht <-> Vak wordt in VakConfiguration geconfigureerd.
    }
}
