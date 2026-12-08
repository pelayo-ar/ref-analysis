using Microsoft.EntityFrameworkCore;
using RefAnalysis.Infrastructure.Persistencia;
using Xunit;

namespace RefAnalysis.Tests.Persistencia;

public sealed class InicializacionTests : IDisposable
{
    private readonly BaseDatosTemporal _baseDatos = new();

    public void Dispose() => _baseDatos.Dispose();

    [Fact]
    public async Task MigrarCreaLaBaseYUnaSegundaEjecucionNoCambiaNada()
    {
        await BaseDatosRefAnalysis.MigrarAsync(_baseDatos.Ruta);
        var (aplicadasPrimera, pendientesPrimera) = await EstadoMigracionesAsync();

        await BaseDatosRefAnalysis.MigrarAsync(_baseDatos.Ruta);
        var (aplicadasSegunda, pendientesSegunda) = await EstadoMigracionesAsync();

        Assert.True(aplicadasPrimera > 0);
        Assert.Equal(0, pendientesPrimera);
        Assert.Equal(aplicadasPrimera, aplicadasSegunda);
        Assert.Equal(0, pendientesSegunda);
    }

    private async Task<(int Aplicadas, int Pendientes)> EstadoMigracionesAsync()
    {
        using var contexto = _baseDatos.CrearContexto();
        var aplicadas = await contexto.Database.GetAppliedMigrationsAsync();
        var pendientes = await contexto.Database.GetPendingMigrationsAsync();
        return (aplicadas.Count(), pendientes.Count());
    }
}