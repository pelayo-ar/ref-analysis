using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public sealed class RepositorioAtributos(IDbContextFactory<RefAnalysisDbContext> fabrica)
    : IRepositorioAtributos
{
    public async Task<IReadOnlyList<DefinicionAtributo>> ObtenerDefinicionesAsync(CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        var definiciones = await contexto.Set<DefinicionAtributo>()
            .AsNoTracking()
            .ToListAsync(ct);

        return definiciones
            .OrderBy(d => d.Orden)
            .ThenBy(d => d.Nombre, ClaveNombre.Orden)
            .ToList();
    }

    public async Task<IReadOnlyList<OpcionAtributo>> ObtenerOpcionesAsync(CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        return await contexto.Set<OpcionAtributo>()
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task AgregarDefinicionAsync(DefinicionAtributo definicion, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<DefinicionAtributo>().Add(definicion);
        await contexto.SaveChangesAsync(ct);
    }

    public async Task ActualizarDefinicionAsync(DefinicionAtributo definicion, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<DefinicionAtributo>().Update(definicion);
        await contexto.SaveChangesAsync(ct);
    }

    public async Task AgregarOpcionesAsync(IEnumerable<OpcionAtributo> opciones, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<OpcionAtributo>().AddRange(opciones);
        await contexto.SaveChangesAsync(ct);
    }

    public async Task ActualizarOpcionesAsync(IEnumerable<OpcionAtributo> opciones, CancellationToken ct = default)
    {
        await using var contexto = fabrica.CreateDbContext();
        contexto.Set<OpcionAtributo>().UpdateRange(opciones);
        await contexto.SaveChangesAsync(ct);
    }
}