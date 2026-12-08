using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;
using RefAnalysis.Infrastructure.Persistencia;
using Xunit;

namespace RefAnalysis.Tests.Persistencia;

public sealed class AtributosPersistenciaTests : IDisposable
{
    private readonly BaseDatosTemporal _baseDatos = new();
    private readonly RepositorioAtributos _repositorio;
    private readonly ServicioAtributos _servicio;

    public AtributosPersistenciaTests()
    {
        using (var contexto = _baseDatos.CrearContexto())
        {
            contexto.Database.EnsureCreated();
        }

        _repositorio = new RepositorioAtributos(new FabricaContextoTemporal(_baseDatos));
        _servicio = new ServicioAtributos(_repositorio);
    }

    public void Dispose() => _baseDatos.Dispose();

    [Fact]
    public async Task GuardaTipoYAmbitoYLosRecupera()
    {
        await _servicio.CrearDefinicionAsync("Temporada", TipoDato.Texto, AmbitoAtributo.Partido);

        var definiciones = await _servicio.ObtenerDefinicionesAsync();

        Assert.Equal(TipoDato.Texto, definiciones.Single().Tipo);
        Assert.Equal(AmbitoAtributo.Partido, definiciones.Single().Ambito);
    }

    [Fact]
    public async Task ValoracionGuardaSusOpcionesFijasEnOrden()
    {
        var definicion = await _servicio.CrearDefinicionAsync("Decisión", TipoDato.Valoracion, AmbitoAtributo.Clip);

        var opciones = await _servicio.ObtenerOpcionesAsync(definicion.Id);

        Assert.Equal(new[] { "Correcta", "Incorrecta", "Dudosa" }, opciones.Select(o => o.Nombre));
    }

    [Fact]
    public async Task DatosDeLaDefinicionSePersistenYSeActualizan()
    {
        var definicion = await _servicio.CrearDefinicionAsync(
            "Temporada", TipoDato.Texto, AmbitoAtributo.Partido, descripcion: "Ej. 2026/2027");

        await _servicio.ActualizarDatosDefinicionAsync(
            definicion.Id, "Temporada en curso", esObligatorio: true, permiteValoresPersonalizados: false);

        var leida = (await _servicio.ObtenerDefinicionesAsync()).Single();
        Assert.Equal("Temporada en curso", leida.Descripcion);
        Assert.True(leida.EsObligatorio);
    }

    [Fact]
    public async Task DesactivarSePersiste()
    {
        var definicion = await _servicio.CrearDefinicionAsync("Temporada", TipoDato.Texto, AmbitoAtributo.Partido);

        await _servicio.CambiarActivoDefinicionAsync(definicion.Id, false);

        Assert.False((await _servicio.ObtenerDefinicionesAsync()).Single().Activo);
    }

    [Fact]
    public async Task RenombrarLiberaElNombreAnterior()
    {
        var definicion = await _servicio.CrearDefinicionAsync("Temporada", TipoDato.Texto, AmbitoAtributo.Partido);

        await _servicio.RenombrarDefinicionAsync(definicion.Id, "Campaña");

        // El nombre anterior queda libre y el nuevo ocupado.
        await _servicio.CrearDefinicionAsync("Temporada", TipoDato.Numero, AmbitoAtributo.Clip);
        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.CrearDefinicionAsync("campaña", TipoDato.Numero, AmbitoAtributo.Clip));
    }

    [Fact]
    public async Task LaBaseDeDatosRechazaUnaDefinicionConNombreRepetido()
    {
        await _repositorio.AgregarDefinicionAsync(new DefinicionAtributo("Temporada", TipoDato.Texto, AmbitoAtributo.Partido));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => _repositorio.AgregarDefinicionAsync(new DefinicionAtributo("temporada", TipoDato.Numero, AmbitoAtributo.Clip)));
    }

    [Fact]
    public async Task LaBaseDeDatosRechazaDosOpcionesIgualesEnElMismoAtributo()
    {
        var definicion = new DefinicionAtributo("Equipación", TipoDato.SeleccionUnica, AmbitoAtributo.Clip);
        await _repositorio.AgregarDefinicionAsync(definicion);

        await Assert.ThrowsAsync<DbUpdateException>(() => _repositorio.AgregarOpcionesAsync(
            new[]
            {
                new OpcionAtributo("Sí", definicion.Id),
                new OpcionAtributo("sí", definicion.Id)
            }));
    }

    [Fact]
    public async Task LaMismaOpcionEnOtroAtributoSePermiteEnLaBaseDeDatos()
    {
        var primera = new DefinicionAtributo("Primera", TipoDato.SeleccionUnica, AmbitoAtributo.Clip);
        var segunda = new DefinicionAtributo("Segunda", TipoDato.SeleccionUnica, AmbitoAtributo.Clip);
        await _repositorio.AgregarDefinicionAsync(primera);
        await _repositorio.AgregarDefinicionAsync(segunda);

        await _repositorio.AgregarOpcionesAsync(new[] { new OpcionAtributo("Sí", primera.Id) });
        await _repositorio.AgregarOpcionesAsync(new[] { new OpcionAtributo("Sí", segunda.Id) });

        Assert.Equal(2, (await _repositorio.ObtenerOpcionesAsync()).Count);
    }
}