using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Infrastructure.Persistencia;
using Xunit;

namespace RefAnalysis.Tests.Persistencia;

public sealed class RepositorioCatalogoTests : IDisposable
{
    private readonly BaseDatosTemporal _baseDatos = new();
    private readonly RepositorioCatalogo<Equipo> _repositorio;

    public RepositorioCatalogoTests()
    {
        // Creamos el esquema desde el modelo actual para que las pruebas no dependan de las migraciones.
        using (var contexto = _baseDatos.CrearContexto())
        {
            contexto.Database.EnsureCreated();
        }

        _repositorio = new RepositorioCatalogo<Equipo>(new FabricaContextoTemporal(_baseDatos));
    }

    public void Dispose() => _baseDatos.Dispose();

    [Fact]
    public async Task ObtenerTodosDevuelveLosElementosOrdenadosPorNombre()
    {
        await _repositorio.AgregarAsync(new Equipo("Zeta"));
        await _repositorio.AgregarAsync(new Equipo("Alfa"));

        var elementos = await _repositorio.ObtenerTodosAsync();

        Assert.Equal(new[] { "Alfa", "Zeta" }, elementos.Select(e => e.Nombre));
    }

    [Fact]
    public async Task ObtenerPorNombreEncuentraElementoSinDistinguirMayusculas()
    {
        await _repositorio.AgregarAsync(new Equipo("Balonmano Club"));

        var encontrado = await _repositorio.ObtenerPorNombreAsync("balonmano club");

        Assert.NotNull(encontrado);
    }

    [Fact]
    public async Task LaBaseDeDatosRechazaUnNombreRepetidoSinDistinguirMayusculas()
    {
        await _repositorio.AgregarAsync(new Equipo("Club"));

        await Assert.ThrowsAsync<DbUpdateException>(() => _repositorio.AgregarAsync(new Equipo("CLUB")));
    }

    [Fact]
    public async Task ActualizarGuardaElEstadoDesactivadoYLoLeeDespues()
    {
        var equipo = new Equipo("Club");
        await _repositorio.AgregarAsync(equipo);
        equipo.Desactivar();

        await _repositorio.ActualizarAsync(equipo);

        var leido = await _repositorio.ObtenerPorNombreAsync("Club");
        Assert.NotNull(leido);
        Assert.False(leido.Activo);
    }
}