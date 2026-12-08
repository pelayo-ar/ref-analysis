using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

/// <summary>
/// Configura el árbol de etiquetas. No hereda de CatalogoConfiguracion, porque aquí la unicidad es entre hermanos y no global.
/// </summary>
public sealed class NodoEtiquetaConfiguracion : IEntityTypeConfiguration<NodoEtiqueta>
{
    public void Configure(EntityTypeBuilder<NodoEtiqueta> builder)
    {
        builder.ToTable("NodosEtiqueta");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Nombre)
            .IsRequired()
            .HasMaxLength(200)
            .UseCollation("NOCASE");

        builder.Property(n => n.Orden).IsRequired();

        builder.HasOne<NodoEtiqueta>()
            .WithMany()
            .HasForeignKey(n => n.PadreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Hermanos con el mismo nombre bajo el mismo padre.
        builder.HasIndex(n => new { n.PadreId, n.Nombre })
            .IsUnique()
            .HasFilter("\"PadreId\" IS NOT NULL");

        // Raíces: SQLite considera distintos los NULL, así que este índice parcial compara las raíces entre sí.
        builder.HasIndex(n => n.Nombre)
            .IsUnique()
            .HasFilter("\"PadreId\" IS NULL");
    }
}