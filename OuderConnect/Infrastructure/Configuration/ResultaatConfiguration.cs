using Domain.Model.Resultaten;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class ResultaatConfiguration : IEntityTypeConfiguration<Resultaat>
{
    public void Configure(EntityTypeBuilder<Resultaat> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Punt)
            .IsRequired();

        builder.HasIndex(r => new { r.KindId, r.VakId })
            .IsUnique();

        builder.HasOne(r => r.Kind)
            .WithMany(k => k.Resultaten)
            .HasForeignKey(r => r.KindId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Vak)
            .WithMany()
            .HasForeignKey(r => r.VakId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
