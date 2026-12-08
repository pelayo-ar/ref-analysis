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
        await using var contexto = fabrica.CreateDbContext();
        var elementos = await contexto.Set<T>()
            .AsNoTracking()
            .ToListAsync(ct);

        // SQLite ordena por código Unicode y dejaría la Ñ y las mayúsculas fuera de sitio, así que ordenamos aquí.
        return elementos.OrderBy(e => e.Nombre, ClaveNombre.Orden).ToList();
    }

    public async Task<T?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default)
    {
        var clave = ClaveNombre.De(nombre);

        await using var contexto = fabrica.CreateDbContext();
        return await contexto.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                e => EF.Property<string?>(e, RefAnalysisDbContext.PropiedadClaveNombre) == clave,
                ct);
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