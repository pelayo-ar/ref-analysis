using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;
using RefAnalysis.Infrastructure.Persistencia;
using Xunit;

namespace RefAnalysis.Tests.Persistencia;

public sealed class ArbolEtiquetasPersistenciaTests : IDisposable
{
    private readonly BaseDatosTemporal _baseDatos = new();
    private readonly RepositorioNodosEtiqueta _repositorio;
    private readonly ServicioArbolEtiquetas _servicio;

    public ArbolEtiquetasPersistenciaTests()
    {
        using (var contexto = _baseDatos.CrearContexto())
        {
            contexto.Database.EnsureCreated();
        }

        _repositorio = new RepositorioNodosEtiqueta(new FabricaContextoTemporal(_baseDatos));
        _servicio = new ServicioArbolEtiquetas(_repositorio);
    }

    public void Dispose() => _baseDatos.Dispose();

    [Fact]
    public async Task GuardaPadreYOrdenYLosRecupera()
    {
        var padre = new NodoEtiqueta("Técnico");
        var hijo = new NodoEtiqueta("Golpe franco", padre.Id, 2);
        await _repositorio.AgregarAsync(padre);
        await _repositorio.AgregarAsync(hijo);

        var todos = await _repositorio.ObtenerTodosAsync();

        var leido = todos.Single(n => n.Nombre == "Golpe franco");
        Assert.Equal<Guid?>(padre.Id, leido.PadreId);
        Assert.Equal(2, leido.Orden);
    }

    [Fact]
    public async Task RaicesConMismoNombreSeRechazanEnLaBaseDeDatos()
    {
        await _repositorio.AgregarAsync(new NodoEtiqueta("Disciplinario"));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => _repositorio.AgregarAsync(new NodoEtiqueta("DISCIPLINARIO")));
    }

    [Fact]
    public async Task MismoNombreEntreHermanosSeRechazaEnLaBaseDeDatos()
    {
        var padre = new NodoEtiqueta("Disciplinario");
        await _repositorio.AgregarAsync(padre);
        await _repositorio.AgregarAsync(new NodoEtiqueta("Amonestación", padre.Id, 0));

        await Assert.ThrowsAsync<DbUpdateException>(
            () => _repositorio.AgregarAsync(new NodoEtiqueta("amonestación", padre.Id, 1)));
    }

    [Fact]
    public async Task MismoNombreBajoDistintoPadreSePermite()
    {
        var p1 = new NodoEtiqueta("P1");
        var p2 = new NodoEtiqueta("P2");
        await _repositorio.AgregarAsync(p1);
        await _repositorio.AgregarAsync(p2);
        await _repositorio.AgregarAsync(new NodoEtiqueta("Otros", p1.Id, 0));

        await _repositorio.AgregarAsync(new NodoEtiqueta("Otros", p2.Id, 0));

        var todos = await _repositorio.ObtenerTodosAsync();
        Assert.Equal(4, todos.Count);
    }

    [Fact]
    public async Task BajarPersisteElNuevoOrden()
    {
        var padre = await _servicio.CrearAsync("Padre", null);
        var a = await _servicio.CrearAsync("A", padre.Id);
        await _servicio.CrearAsync("B", padre.Id);

        await _servicio.BajarAsync(a.Id);

        var leido = (await _servicio.ObtenerTodosAsync()).Single(n => n.Id == a.Id);
        Assert.Equal(1, leido.Orden);
    }

    [Fact]
    public async Task DesactivarSubarbolSePersiste()
    {
        var a = await _servicio.CrearAsync("A", null);
        await _servicio.CrearAsync("B", a.Id);

        var afectados = await _servicio.DesactivarAsync(a.Id);

        var todos = await _servicio.ObtenerTodosAsync();
        Assert.Equal(2, afectados);
        Assert.All(todos, n => Assert.False(n.Activo));
    }

    [Fact]
    public async Task MoverBajoUnPadreDesactivadoSePersiste()
    {
        var inactivo = await _servicio.CrearAsync("Inactivo", null);
        await _servicio.DesactivarAsync(inactivo.Id);
        var origen = await _servicio.CrearAsync("Origen", null);
        var hijo = await _servicio.CrearAsync("Hijo", origen.Id);

        await _servicio.MoverAsync(hijo.Id, inactivo.Id);

        var leido = (await _servicio.ObtenerTodosAsync()).Single(n => n.Id == hijo.Id);
        Assert.Equal<Guid?>(inactivo.Id, leido.PadreId);
        Assert.True(leido.Activo);
    }
}