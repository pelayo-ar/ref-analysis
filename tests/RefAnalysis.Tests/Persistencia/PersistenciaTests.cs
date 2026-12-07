using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Estados;
using RefAnalysis.Infrastructure.Persistencia;

namespace RefAnalysis.Tests.Persistencia;

public class PersistenciaTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 7, 10, 0, 0, TimeSpan.Zero);
    private const string HuellaValida = "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855";

    private static async Task<RefAnalysisDbContext> CrearMigradoAsync(BaseDatosTemporal bd)
    {
        var contexto = bd.CrearContexto();
        await contexto.Database.MigrateAsync();
        return contexto;
    }

    [Fact]
    public async Task Migrar_crea_las_tablas_y_puede_repetirse()
    {
        using var bd = new BaseDatosTemporal();

        await using (var ctx = await CrearMigradoAsync(bd))
        {
            Assert.Equal(0, await ctx.Clips.CountAsync());
        }

        // Una segunda migración sobre la misma base no debe fallar.
        await using var ctx2 = await CrearMigradoAsync(bd);
        Assert.Equal(0, await ctx2.Partidos.CountAsync());
    }

    [Fact]
    public async Task Clip_se_guarda_y_se_recupera_con_su_huella_y_estados()
    {
        using var bd = new BaseDatosTemporal();
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);
        clip.AsignarHuella(HuellaValida, Ahora);
        clip.CambiarEstado(EstadoClasificacion.Dudoso, Ahora);

        await using (var ctx = await CrearMigradoAsync(bd))
        {
            ctx.Clips.Add(clip);
            await ctx.SaveChangesAsync();
        }

        await using var lectura = bd.CrearContexto();
        var recuperado = await lectura.Clips.SingleAsync(c => c.Id == clip.Id);

        Assert.Equal(@"D:\Videos\accion_01.mp4", recuperado.RutaOriginal);
        Assert.Equal(HuellaValida.ToLowerInvariant(), recuperado.ContenidoSha256);
        Assert.Equal(EstadoHuella.Calculado, recuperado.EstadoDeHuella);
        Assert.Equal(EstadoClasificacion.Dudoso, recuperado.EstadoDeClasificacion);
        Assert.Equal(Ahora, recuperado.CreadoEn);
    }

    [Fact]
    public async Task Partido_sin_datos_se_guarda_y_se_recupera()
    {
        using var bd = new BaseDatosTemporal();
        var partido = new Partido(new DatosPartido(null, null, null, null, null, null, null, null));

        await using (var ctx = await CrearMigradoAsync(bd))
        {
            ctx.Partidos.Add(partido);
            await ctx.SaveChangesAsync();
        }

        await using var lectura = bd.CrearContexto();
        var recuperado = await lectura.Partidos.SingleAsync(p => p.Id == partido.Id);

        Assert.Null(recuperado.Fecha);
        Assert.Null(recuperado.EquipoLocalId);
        Assert.Null(recuperado.JornadaORonda);
    }

    [Fact]
    public async Task Partido_con_catalogos_guarda_fecha_jornada_y_referencias()
    {
        using var bd = new BaseDatosTemporal();
        var local = new Equipo("BM Gijón");
        var visitante = new Equipo("BM Oviedo");
        var competicion = new Competicion("Liga");
        var partido = new Partido(new DatosPartido(
            local.Id, visitante.Id, null, competicion.Id,
            new DateOnly(2026, 12, 7), "Jornada 3", null, null));

        await using (var ctx = await CrearMigradoAsync(bd))
        {
            ctx.AddRange(local, visitante, competicion);
            await ctx.SaveChangesAsync();

            ctx.Partidos.Add(partido);
            await ctx.SaveChangesAsync();
        }

        await using var lectura = bd.CrearContexto();
        var recuperado = await lectura.Partidos.SingleAsync(p => p.Id == partido.Id);

        Assert.Equal(local.Id, recuperado.EquipoLocalId);
        Assert.Equal(visitante.Id, recuperado.EquipoVisitanteId);
        Assert.Equal(competicion.Id, recuperado.CompeticionId);
        Assert.Equal(new DateOnly(2026, 12, 7), recuperado.Fecha);
        Assert.Equal("Jornada 3", recuperado.JornadaORonda);
    }

    [Fact]
    public async Task Partido_con_equipo_inexistente_se_rechaza()
    {
        using var bd = new BaseDatosTemporal();
        await using var ctx = await CrearMigradoAsync(bd);

        var partido = new Partido(new DatosPartido(Guid.NewGuid(), null, null, null, null, null, null, null));
        ctx.Partidos.Add(partido);

        await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
    }

    [Fact]
    public async Task Arbitro_guarda_su_federacion()
    {
        using var bd = new BaseDatosTemporal();
        var federacion = new Federacion("Federación Asturiana");
        var arbitro = new Arbitro("Ana", "Pérez", federacion.Id);

        await using (var ctx = await CrearMigradoAsync(bd))
        {
            ctx.AddRange(federacion, arbitro);
            await ctx.SaveChangesAsync();
        }

        await using var lectura = bd.CrearContexto();
        var recuperado = await lectura.Arbitros.SingleAsync(a => a.Id == arbitro.Id);

        Assert.Equal("Pérez", recuperado.Apellidos);
        Assert.Equal(federacion.Id, recuperado.FederacionId);
    }

    [Fact]
    public async Task Desactivar_un_catalogo_se_persiste()
    {
        using var bd = new BaseDatosTemporal();
        var equipo = new Equipo("BM Gijón");

        await using (var ctx = await CrearMigradoAsync(bd))
        {
            ctx.Equipos.Add(equipo);
            await ctx.SaveChangesAsync();
        }

        await using (var ctx = bd.CrearContexto())
        {
            var cargado = await ctx.Equipos.SingleAsync(e => e.Id == equipo.Id);
            cargado.Desactivar();
            await ctx.SaveChangesAsync();
        }

        await using var lectura = bd.CrearContexto();
        var recuperado = await lectura.Equipos.SingleAsync(e => e.Id == equipo.Id);
        Assert.False(recuperado.Activo);
    }
}