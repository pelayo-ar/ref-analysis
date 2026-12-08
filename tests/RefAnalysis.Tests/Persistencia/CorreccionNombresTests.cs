using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Infrastructure.Persistencia;
using Xunit;

namespace RefAnalysis.Tests.Persistencia;

public sealed class CorreccionNombresTests : IDisposable
{
    private readonly BaseDatosTemporal _baseDatos = new();
    private readonly RepositorioCatalogo<Equipo> _repositorio;

    public CorreccionNombresTests()
    {
        using (var contexto = _baseDatos.CrearContexto())
        {
            contexto.Database.EnsureCreated();
        }

        _repositorio = new RepositorioCatalogo<Equipo>(new FabricaContextoTemporal(_baseDatos));
    }

    public void Dispose() => _baseDatos.Dispose();

    [Theory]
    [InlineData("Club", "club")]
    [InlineData("Élite", "élite")]
    [InlineData("Ñandú", "ñANDÚ")]
    [InlineData("Golpe franco", "golpe  FRANCO")]
    public async Task NombresQueSoloDifierenEnMayusculasOEspaciosSeRechazan(string original, string repetido)
    {
        await _repositorio.AgregarAsync(new Equipo(original));

        await Assert.ThrowsAsync<DbUpdateException>(() => _repositorio.AgregarAsync(new Equipo(repetido)));
    }

    [Theory]
    [InlineData("Técnico", "Tecnico")]
    [InlineData("Año", "Ano")]
    public async Task NombresQueDifierenEnTildeOEnnSeAceptan(string primero, string segundo)
    {
        await _repositorio.AgregarAsync(new Equipo(primero));
        await _repositorio.AgregarAsync(new Equipo(segundo));

        var todos = await _repositorio.ObtenerTodosAsync();

        Assert.Equal(2, todos.Count);
    }

    [Fact]
    public async Task ObtenerPorNombreEncuentraLetrasNoAscii()
    {
        await _repositorio.AgregarAsync(new Equipo("Ñu"));

        var encontrado = await _repositorio.ObtenerPorNombreAsync("ñU");

        Assert.NotNull(encontrado);
    }

    [Fact]
    public async Task OrdenaSegunElAlfabetoEspanol()
    {
        await _repositorio.AgregarAsync(new Equipo("Zeta"));
        await _repositorio.AgregarAsync(new Equipo("Ñandú"));
        await _repositorio.AgregarAsync(new Equipo("Oso"));

        var todos = await _repositorio.ObtenerTodosAsync();

        Assert.Equal(new[] { "Ñandú", "Oso", "Zeta" }, todos.Select(e => e.Nombre));
    }

    [Fact]
    public async Task CompletarClavesRellenaLasFilasAnterioresALaClave()
    {
        // Creamos la fila con EF para que el Id tenga el mismo formato que en la base.
        using (var contexto = _baseDatos.CrearContexto())
        {
            contexto.Equipos.Add(new Equipo("Club Antiguo"));
            await contexto.SaveChangesAsync();
        }

        // Simulamos una fila anterior a la clave: quitamos la clave con SQL.
        using (var contexto = _baseDatos.CrearContexto())
        {
            await contexto.Database.ExecuteSqlRawAsync("UPDATE Equipos SET ClaveNombre = NULL");
        }

        using (var contexto = _baseDatos.CrearContexto())
        {
            var sinClave = await contexto.Equipos
                .CountAsync(e => EF.Property<string?>(e, RefAnalysisDbContext.PropiedadClaveNombre) == null);
            Assert.Equal(1, sinClave);

            await contexto.CompletarClavesNombreAsync();
        }

        var encontrado = await _repositorio.ObtenerPorNombreAsync("club antiguo");
        Assert.NotNull(encontrado);
    }
}