using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;
using Xunit;

namespace RefAnalysis.Tests.Servicios;

public sealed class ServicioArbolEtiquetasTests
{
    private readonly ServicioArbolEtiquetas _servicio = new(new RepositorioNodosEnMemoria());

    [Fact]
    public async Task CrearAsignaOrdenCorrelativoEntreHermanos()
    {
        var padre = await _servicio.CrearAsync("Técnico", null);
        var primero = await _servicio.CrearAsync("Golpe franco", padre.Id);
        var segundo = await _servicio.CrearAsync("7 metros", padre.Id);

        Assert.Equal(0, primero.Orden);
        Assert.Equal(1, segundo.Orden);
    }

    [Fact]
    public async Task CrearRechazaUnNombreRepetidoEntreHermanosSinDistinguirMayusculas()
    {
        var padre = await _servicio.CrearAsync("Técnico", null);
        await _servicio.CrearAsync("Golpe franco", padre.Id);

        var ex = await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.CrearAsync("golpe FRANCO", padre.Id));

        Assert.True(ex.EstaActivo);
    }

    [Fact]
    public async Task MismoNombreBajoDistintoPadrePuedeExistir()
    {
        var a = await _servicio.CrearAsync("A", null);
        var b = await _servicio.CrearAsync("B", null);
        await _servicio.CrearAsync("Otros", a.Id);

        var otros = await _servicio.CrearAsync("Otros", b.Id);

        Assert.Equal(b.Id, otros.PadreId);
    }

    [Fact]
    public async Task RaicesConElMismoNombreSeRechazan()
    {
        await _servicio.CrearAsync("Disciplinario", null);

        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.CrearAsync("Disciplinario", null));
    }

    [Fact]
    public async Task CrearBajoUnPadreInexistenteSeRechaza()
    {
        await Assert.ThrowsAsync<OperacionArbolNoPermitidaException>(
            () => _servicio.CrearAsync("Huérfano", Guid.NewGuid()));
    }

    [Fact]
    public async Task MoverDentroDeSuSubarbolSeRechaza()
    {
        var a = await _servicio.CrearAsync("A", null);
        var b = await _servicio.CrearAsync("B", a.Id);

        await Assert.ThrowsAsync<OperacionArbolNoPermitidaException>(
            () => _servicio.MoverAsync(a.Id, b.Id));
    }

    [Fact]
    public async Task MoverActualizaPadreYOrden()
    {
        var a = await _servicio.CrearAsync("A", null);
        var b = await _servicio.CrearAsync("B", null);
        var c = await _servicio.CrearAsync("C", a.Id);

        await _servicio.MoverAsync(c.Id, b.Id);

        Assert.Equal(b.Id, c.PadreId);
        Assert.Equal(0, c.Orden);
    }

    [Fact]
    public async Task MoverAOtroPadreConNombreRepetidoSeRechaza()
    {
        var p1 = await _servicio.CrearAsync("P1", null);
        var p2 = await _servicio.CrearAsync("P2", null);
        await _servicio.CrearAsync("X", p1.Id);
        var x2 = await _servicio.CrearAsync("X", p2.Id);

        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.MoverAsync(x2.Id, p1.Id));
    }

    [Fact]
    public async Task BajarYSubirIntercambianElOrdenConElHermano()
    {
        var padre = await _servicio.CrearAsync("Padre", null);
        var a = await _servicio.CrearAsync("A", padre.Id);
        var b = await _servicio.CrearAsync("B", padre.Id);

        await _servicio.BajarAsync(a.Id);
        Assert.Equal(1, a.Orden);
        Assert.Equal(0, b.Orden);

        await _servicio.SubirAsync(a.Id);
        Assert.Equal(0, a.Orden);
        Assert.Equal(1, b.Orden);
    }

    [Fact]
    public async Task SubirElPrimeroNoCambiaNada()
    {
        var padre = await _servicio.CrearAsync("Padre", null);
        var a = await _servicio.CrearAsync("A", padre.Id);

        await _servicio.SubirAsync(a.Id);

        Assert.Equal(0, a.Orden);
    }

    [Fact]
    public async Task DesactivarAplicaAlSubarbolYDevuelveCuantosNodos()
    {
        var a = await _servicio.CrearAsync("A", null);
        var b = await _servicio.CrearAsync("B", a.Id);
        var c = await _servicio.CrearAsync("C", b.Id);

        var afectados = await _servicio.DesactivarAsync(a.Id);

        Assert.Equal(3, afectados);
        Assert.False(a.Activo);
        Assert.False(b.Activo);
        Assert.False(c.Activo);
    }

    [Fact]
    public async Task ContarAfectadosSoloCuentaLosNodosActivos()
    {
        var a = await _servicio.CrearAsync("A", null);
        var b = await _servicio.CrearAsync("B", a.Id);
        await _servicio.CrearAsync("C", b.Id);
        await _servicio.DesactivarAsync(b.Id);

        var cuantos = await _servicio.ContarAfectadosAlDesactivarAsync(a.Id);

        Assert.Equal(1, cuantos);
    }

    [Fact]
    public async Task ActivarSoloReactivaElNodoSeleccionado()
    {
        var a = await _servicio.CrearAsync("A", null);
        var b = await _servicio.CrearAsync("B", a.Id);
        var c = await _servicio.CrearAsync("C", b.Id);
        await _servicio.DesactivarAsync(a.Id);

        await _servicio.ActivarAsync(b.Id);

        Assert.True(b.Activo);
        Assert.False(a.Activo);
        Assert.False(c.Activo);
    }

    [Fact]
    public async Task RenombrarARepetidoNoModificaElNodo()
    {
        await _servicio.CrearAsync("Alfa", null);
        var beta = await _servicio.CrearAsync("Beta", null);

        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.RenombrarAsync(beta.Id, "alfa"));

        Assert.Equal("Beta", beta.Nombre);
    }
}