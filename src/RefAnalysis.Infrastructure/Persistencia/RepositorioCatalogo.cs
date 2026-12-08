using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class RepositorioCatalogo<T>(IDbContextFactory<RefAnalysisDbContext> fabrica)
    : IRepositorioCatalogo<T>
    where T : ElementoCatalogo
{
    public async Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default)
    {
        // Un contexto corto por operación: no compartimos el DbContext entre llamadas.
        await using var contexto = fabrica.CreateDbContext();
        return await contexto.Set<T>()
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .ToListAsync(ct);
    }

    public async Task<T?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        return await contexto.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Nombre == nombre, ct);
    }

    public async Task AgregarAsync(T elemento, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<T>().Add(elemento);
        await contexto.SaveChangesAsync(ct);
    }

    public async Task ActualizarAsync(T elemento, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<T>().Update(elemento);
        await contexto.SaveChangesAsync(ct);
    }
}