using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;
using Xunit;

namespace RefAnalysis.Tests.Servicios;

public sealed class ServicioCatalogoTests
{
    private readonly ServicioCatalogo<Equipo> _servicio = new(new RepositorioEnMemoria<Equipo>());

    [Fact]
    public async Task CrearAñadeUnElementoActivo()
    {
        await _servicio.CrearAsync(new Equipo("Club"));

        var elementos = await _servicio.ObtenerTodosAsync();

        Assert.Single(elementos);
        Assert.True(elementos[0].Activo);
    }

    [Fact]
    public async Task CrearRechazaUnNombreActivoRepetido()
    {
        await _servicio.CrearAsync(new Equipo("Club"));

        var ex = await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.CrearAsync(new Equipo("club")));

        Assert.True(ex.EstaActivo);
    }

    [Fact]
    public async Task CrearRechazaUnNombreDesactivadoYIndicaElExistente()
    {
        var existente = new Equipo("Club");
        await _servicio.CrearAsync(existente);
        await _servicio.CambiarActivoAsync(existente, false);

        var ex = await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.CrearAsync(new Equipo("Club")));

        Assert.False(ex.EstaActivo);
        Assert.Equal(existente.Id, ex.IdExistente);
    }

    [Fact]
    public async Task RenombrarAUnNombreRepetidoLanzaExcepcion()
    {
        await _servicio.CrearAsync(new Equipo("Alfa"));
        var beta = new Equipo("Beta");
        await _servicio.CrearAsync(beta);

        await Assert.ThrowsAsync<NombreDuplicadoException>(() => _servicio.RenombrarAsync(beta, "alfa"));
    }

    [Fact]
    public async Task RenombrarPermiteCambiarSoloMayusculasDelPropioElemento()
    {
        var equipo = new Equipo("club");
        await _servicio.CrearAsync(equipo);

        await _servicio.RenombrarAsync(equipo, "Club");

        Assert.Equal("Club", equipo.Nombre);
    }

    [Fact]
    public async Task RenombrarAVacioLanzaArgumentException()
    {
        var equipo = new Equipo("Club");
        await _servicio.CrearAsync(equipo);

        await Assert.ThrowsAsync<ArgumentException>(() => _servicio.RenombrarAsync(equipo, "  "));
    }

    [Fact]
    public async Task DesactivarYReactivarCambianElEstado()
    {
        var equipo = new Equipo("Club");
        await _servicio.CrearAsync(equipo);

        await _servicio.CambiarActivoAsync(equipo, false);
        Assert.False(equipo.Activo);

        await _servicio.CambiarActivoAsync(equipo, true);
        Assert.True(equipo.Activo);
    }
}