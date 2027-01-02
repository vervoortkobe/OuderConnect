using Domain.Model.Leerkrachten;
using Domain.Model.Vakken;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class VakConfiguration : IEntityTypeConfiguration<Vak>
{
    public void Configure(EntityTypeBuilder<Vak> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Naam)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(v => v.Naam)
            .IsUnique();

        // Veel-op-veel: een vak wordt door meerdere leerkrachten gegeven en een leerkracht kan meerdere vakken geven.
        builder.HasMany(v => v.Leerkrachten)
            .WithMany(l => l.Vakken)
            .UsingEntity<LeerkrachtVak>(
                j => j.HasOne(jv => jv.Leerkracht)
                    .WithMany()
                    .HasForeignKey(jv => jv.LeerkrachtId)
                    .OnDelete(DeleteBehavior.Cascade),
                j => j.HasOne(jv => jv.Vak)
                    .WithMany()
                    .HasForeignKey(jv => jv.VakId)
                    .OnDelete(DeleteBehavior.Cascade),
                j => j.HasKey(jv => new { jv.LeerkrachtId, jv.VakId }));
    }
}
