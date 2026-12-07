using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class EquipoConfiguracion() : CatalogoConfiguracion<Equipo>("Equipos") { }

public sealed class CategoriaConfiguracion() : CatalogoConfiguracion<Categoria>("Categorias") { }

public sealed class CompeticionConfiguracion() : CatalogoConfiguracion<Competicion>("Competiciones") { }

public sealed class FederacionConfiguracion() : CatalogoConfiguracion<Federacion>("Federaciones") { }

public sealed class ArbitroConfiguracion() : CatalogoConfiguracion<Arbitro>("Arbitros")
{
    public override void Configure(EntityTypeBuilder<Arbitro> builder)
    {
        base.Configure(builder);

        builder.Property(a => a.Apellidos).HasMaxLength(200);

        builder.HasOne<Federacion>()
            .WithMany()
            .HasForeignKey(a => a.FederacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Categoria>()
            .WithMany()
            .HasForeignKey(a => a.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}