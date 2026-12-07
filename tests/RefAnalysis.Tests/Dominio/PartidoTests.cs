using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Tests.Dominio;

public class PartidoTests
{
    private static DatosPartido SinDatos() =>
        new(null, null, null, null, null, null, null, null);

    [Fact]
    public void Partido_sin_ningun_dato_es_valido()
    {
        var partido = new Partido(SinDatos());

        Assert.NotEqual(Guid.Empty, partido.Id);
        Assert.Null(partido.EquipoLocalId);
        Assert.Null(partido.Arbitro1Id);
        Assert.Null(partido.JornadaORonda);
    }

    [Fact]
    public void Equipo_local_y_visitante_iguales_lanza_excepcion()
    {
        var equipo = Guid.NewGuid();
        var datos = SinDatos() with { EquipoLocalId = equipo, EquipoVisitanteId = equipo };

        Assert.Throws<ArgumentException>(() => new Partido(datos));
    }

    [Fact]
    public void Mismo_arbitro_en_ambas_posiciones_lanza_excepcion()
    {
        var arbitro = Guid.NewGuid();
        var datos = SinDatos() with { Arbitro1Id = arbitro, Arbitro2Id = arbitro };

        Assert.Throws<ArgumentException>(() => new Partido(datos));
    }

    [Fact]
    public void Un_solo_arbitro_informado_es_valido()
    {
        var partido = new Partido(SinDatos() with { Arbitro1Id = Guid.NewGuid() });

        Assert.NotNull(partido.Arbitro1Id);
        Assert.Null(partido.Arbitro2Id);
    }

    [Fact]
    public void Jornada_vacia_se_guarda_como_nula_y_sin_espacios()
    {
        var partido = new Partido(SinDatos() with { JornadaORonda = "   " });
        Assert.Null(partido.JornadaORonda);

        partido.Actualizar(SinDatos() with { JornadaORonda = "  Jornada 3  " });
        Assert.Equal("Jornada 3", partido.JornadaORonda);
    }

    [Fact]
    public void Actualizar_guarda_fecha_y_competicion()
    {
        var competicion = Guid.NewGuid();
        var fecha = new DateOnly(2026, 12, 7);
        var partido = new Partido(SinDatos());

        partido.Actualizar(SinDatos() with { CompeticionId = competicion, Fecha = fecha });

        Assert.Equal(competicion, partido.CompeticionId);
        Assert.Equal(fecha, partido.Fecha);
    }

    [Fact]
    public void Actualizar_con_datos_invalidos_conserva_los_datos_anteriores()
    {
        var local = Guid.NewGuid();
        var partido = new Partido(SinDatos() with { EquipoLocalId = local });
        var mismo = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() =>
            partido.Actualizar(SinDatos() with { EquipoLocalId = mismo, EquipoVisitanteId = mismo }));

        Assert.Equal(local, partido.EquipoLocalId);
    }
}
