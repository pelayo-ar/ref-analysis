using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RefAnalysis.Infrastructure.Persistencia;

/// <summary>
/// Permite a las herramientas de diseño de EF Core crear el contexto sin depender de la aplicación.
/// </summary>
public sealed class RefAnalysisDbContextFactory : IDesignTimeDbContextFactory<RefAnalysisDbContext>
{
    public RefAnalysisDbContext CreateDbContext(string[] args)
    {
        var opciones = new DbContextOptionsBuilder<RefAnalysisDbContext>()
            .UseSqlite($"Data Source={BaseDatosRefAnalysis.PrepararRutaPorDefecto()}")
            .Options;

        return new RefAnalysisDbContext(opciones);
    }
}