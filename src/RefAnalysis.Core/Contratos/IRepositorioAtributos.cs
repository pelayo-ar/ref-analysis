using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Core.Contratos;

/// <summary>
/// Acceso a las definiciones y opciones de atributos.
/// </summary>
public interface IRepositorioAtributos
{
    Task<IReadOnlyList<DefinicionAtributo>> ObtenerDefinicionesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<OpcionAtributo>> ObtenerOpcionesAsync(CancellationToken ct = default);

    Task AgregarDefinicionAsync(DefinicionAtributo definicion, CancellationToken ct = default);

    Task ActualizarDefinicionAsync(DefinicionAtributo definicion, CancellationToken ct = default);

    Task AgregarOpcionesAsync(IEnumerable<OpcionAtributo> opciones, CancellationToken ct = default);

    Task ActualizarOpcionesAsync(IEnumerable<OpcionAtributo> opciones, CancellationToken ct = default);
}