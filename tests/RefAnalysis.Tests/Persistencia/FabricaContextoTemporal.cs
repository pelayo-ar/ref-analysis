using Microsoft.EntityFrameworkCore;
using RefAnalysis.Infrastructure.Persistencia;

namespace RefAnalysis.Tests.Persistencia;

/// <summary>
/// Entrega contextos sobre la base temporal, igual que la fábrica de la aplicación.
/// </summary>
public sealed class FabricaContextoTemporal(BaseDatosTemporal baseDatos)
    : IDbContextFactory<RefAnalysisDbContext>
{
    public RefAnalysisDbContext CreateDbContext() => baseDatos.CrearContexto();
}