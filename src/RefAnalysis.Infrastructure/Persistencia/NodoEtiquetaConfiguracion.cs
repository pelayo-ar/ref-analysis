using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

/// <summary>
/// Configura el árbol de etiquetas. La unicidad es entre hermanos, así que no hereda de CatalogoConfiguracion.
/// </summary>
public sealed class NodoEtiquetaConfiguracion : IEntityTypeConfiguration<NodoEtiqueta>
{
    public void Configure(EntityTypeBuilder<NodoEtiqueta> builder)
    {
        builder.ToTable("NodosEtiqueta");
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Nombre)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.Orden).IsRequired();

        builder.Property<string?>(RefAnalysisDbContext.PropiedadClaveNombre).HasMaxLength(200);

        builder.HasOne<NodoEtiqueta>()
            .WithMany()
            .HasForeignKey(n => n.PadreId)
            .OnDelete(DeleteBehavior.Restrict);

        // Hermanos con la misma clave bajo el mismo padre.
        builder.HasIndex("PadreId", RefAnalysisDbContext.PropiedadClaveNombre)
            .IsUnique()
            .HasFilter("\"PadreId\" IS NOT NULL");

        // Raíces entre sí: SQLite considera distintos los NULL, así que este índice parcial las compara.
        builder.HasIndex(RefAnalysisDbContext.PropiedadClaveNombre)
            .IsUnique()
            .HasFilter("\"PadreId\" IS NULL");
    }
}