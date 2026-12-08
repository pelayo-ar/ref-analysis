using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class DefinicionAtributoConfiguracion() : CatalogoConfiguracion<DefinicionAtributo>("Atributos")
{
    public override void Configure(EntityTypeBuilder<DefinicionAtributo> builder)
    {
        base.Configure(builder);

        builder.Property(d => d.Tipo)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(d => d.Ambito)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(d => d.Descripcion).HasMaxLength(500);
        builder.Property(d => d.EsObligatorio).IsRequired();
        builder.Property(d => d.PermiteValoresPersonalizados).IsRequired();
        builder.Property(d => d.Orden).IsRequired();
    }
}

/// <summary>
/// Opciones de un atributo. La unicidad es por atributo, no global, así que no hereda de CatalogoConfiguracion.
/// </summary>
public sealed class OpcionAtributoConfiguracion : IEntityTypeConfiguration<OpcionAtributo>
{
    public void Configure(EntityTypeBuilder<OpcionAtributo> builder)
    {
        builder.ToTable("OpcionesAtributo");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Nombre)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(o => o.Orden).IsRequired();

        builder.Property<string?>(RefAnalysisDbContext.PropiedadClaveNombre).HasMaxLength(200);

        builder.HasOne<DefinicionAtributo>()
            .WithMany()
            .HasForeignKey(o => o.DefinicionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("DefinicionId", RefAnalysisDbContext.PropiedadClaveNombre).IsUnique();
    }
}