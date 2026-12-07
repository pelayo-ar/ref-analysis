using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class ClipConfiguracion : IEntityTypeConfiguration<Clip>
{
    public void Configure(EntityTypeBuilder<Clip> builder)
    {
        builder.ToTable("Clips");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.RutaOriginal).IsRequired();
        builder.Property(c => c.NombreOriginal).IsRequired();
        builder.Property(c => c.RutaActual).IsRequired();
        builder.Property(c => c.NombreActual).IsRequired();
        builder.Property(c => c.ContenidoSha256).HasMaxLength(64);

        // Guardamos los enums como texto legible en la base de datos.
        builder.Property(c => c.EstadoDeHuella).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(c => c.EstadoDeClasificacion).HasConversion<string>().IsRequired().HasMaxLength(20);

        builder.Property(c => c.CreadoEn).IsRequired();
        builder.Property(c => c.ActualizadoEn).IsRequired();

        builder.HasOne<Partido>()
            .WithMany()
            .HasForeignKey(c => c.PartidoId)
            .OnDelete(DeleteBehavior.Restrict);

        // La huella no es única: dos copias idénticas del vídeo pueden coexistir.
        builder.HasIndex(c => c.ContenidoSha256);
    }
}