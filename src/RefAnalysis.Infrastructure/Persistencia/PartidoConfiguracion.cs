using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class PartidoConfiguracion : IEntityTypeConfiguration<Partido>
{
    public void Configure(EntityTypeBuilder<Partido> builder)
    {
        builder.ToTable("Partidos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.JornadaORonda).HasMaxLength(100);

        builder.HasOne<Equipo>()
            .WithMany()
            .HasForeignKey(p => p.EquipoLocalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Equipo>()
            .WithMany()
            .HasForeignKey(p => p.EquipoVisitanteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Categoria>()
            .WithMany()
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Competicion>()
            .WithMany()
            .HasForeignKey(p => p.CompeticionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Arbitro>()
            .WithMany()
            .HasForeignKey(p => p.Arbitro1Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Arbitro>()
            .WithMany()
            .HasForeignKey(p => p.Arbitro2Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.Fecha);
    }
}