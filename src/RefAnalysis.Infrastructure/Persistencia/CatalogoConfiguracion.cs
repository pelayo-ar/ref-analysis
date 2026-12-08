using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public abstract class CatalogoConfiguracion<T>(string tabla) : IEntityTypeConfiguration<T>
    where T : ElementoCatalogo
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(tabla);
        builder.HasKey(e => e.Id);

        // Sin distinguir mayúsculas: «Club» y «club» son el mismo elemento.
        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(200)
            .UseCollation("NOCASE");

        // El índice único cubre también los elementos desactivados.
        builder.HasIndex(e => e.Nombre).IsUnique();
    }
}