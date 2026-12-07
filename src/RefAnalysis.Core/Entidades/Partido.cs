namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Datos de un partido. Ninguno es obligatorio. Los árbitros se nombran
/// solo cuando se conocen; la acción no registra qué árbitro decidió.
/// </summary>
public sealed record DatosPartido(
    Guid? EquipoLocalId,
    Guid? EquipoVisitanteId,
    Guid? CategoriaId,
    Guid? CompeticionId,
    DateOnly? Fecha,
    string? JornadaORonda,
    Guid? Arbitro1Id,
    Guid? Arbitro2Id);

public class Partido
{
    public Partido(DatosPartido datos)
    {
        Id = Guid.NewGuid();
        Actualizar(datos);
    }

    // Constructor para EF Core. Los valores llegan de la base de datos.
    private Partido()
    {
    }

    public Guid Id { get; }

    public Guid? EquipoLocalId { get; private set; }

    public Guid? EquipoVisitanteId { get; private set; }

    public Guid? CategoriaId { get; private set; }

    public Guid? CompeticionId { get; private set; }

    public DateOnly? Fecha { get; private set; }

    public string? JornadaORonda { get; private set; }

    public Guid? Arbitro1Id { get; private set; }

    public Guid? Arbitro2Id { get; private set; }

    public void Actualizar(DatosPartido datos)
    {
        // Comprobamos solo los pares que están informados: sin datos, el partido es válido.
        if (datos.EquipoLocalId is not null && datos.EquipoLocalId == datos.EquipoVisitanteId)
        {
            throw new ArgumentException("El equipo local y el visitante no pueden ser el mismo.", nameof(datos));
        }

        if (datos.Arbitro1Id is not null && datos.Arbitro1Id == datos.Arbitro2Id)
        {
            throw new ArgumentException("Un mismo árbitro no puede ocupar las dos posiciones.", nameof(datos));
        }

        EquipoLocalId = datos.EquipoLocalId;
        EquipoVisitanteId = datos.EquipoVisitanteId;
        CategoriaId = datos.CategoriaId;
        CompeticionId = datos.CompeticionId;
        Fecha = datos.Fecha;
        JornadaORonda = NormalizarOpcional(datos.JornadaORonda);
        Arbitro1Id = datos.Arbitro1Id;
        Arbitro2Id = datos.Arbitro2Id;
    }

    private static string? NormalizarOpcional(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
