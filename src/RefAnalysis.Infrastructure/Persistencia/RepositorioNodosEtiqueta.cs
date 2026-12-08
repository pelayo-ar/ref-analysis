using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class RepositorioNodosEtiqueta(IDbContextFactory<RefAnalysisDbContext> fabrica)
    : IRepositorioNodosEtiqueta
{
    public async Task<IReadOnlyList<NodoEtiqueta>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        return await contexto.Set<NodoEtiqueta>()
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AgregarAsync(NodoEtiqueta nodo, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<NodoEtiqueta>().Add(nodo);
        await contexto.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(IEnumerable<NodoEtiqueta> nodos, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<NodoEtiqueta>().UpdateRange(nodos);
        await contexto.SaveChangesAsync(ct);
    }
}