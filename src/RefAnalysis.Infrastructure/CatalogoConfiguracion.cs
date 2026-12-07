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
        builder.Property(e => e.Nombre).IsRequired().HasMaxLength(200);
    }
}