using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Tests.Servicios;

/// <summary>
/// Repositorio en memoria de atributos. Guarda las mismas instancias, así que los cambios se ven sin persistir.
/// </summary>
internal sealed class RepositorioAtributosEnMemoria : IRepositorioAtributos
{
    private readonly List<DefinicionAtributo> _definiciones = [];
    private readonly List<OpcionAtributo> _opciones = [];

    public Task<IReadOnlyList<DefinicionAtributo>> ObtenerDefinicionesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<DefinicionAtributo>>(_definiciones.ToList());

    public Task<IReadOnlyList<OpcionAtributo>> ObtenerOpcionesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<OpcionAtributo>>(_opciones.ToList());

    public Task AgregarDefinicionAsync(DefinicionAtributo definicion, CancellationToken ct = default)
    {
        _definiciones.Add(definicion);
        return Task.CompletedTask;
    }

    public Task ActualizarDefinicionAsync(DefinicionAtributo definicion, CancellationToken ct = default) =>
        Task.CompletedTask;

    public Task AgregarOpcionesAsync(IEnumerable<OpcionAtributo> opciones, CancellationToken ct = default)
    {
        _opciones.AddRange(opciones);
        return Task.CompletedTask;
    }

    public Task ActualizarOpcionesAsync(IEnumerable<OpcionAtributo> opciones, CancellationToken ct = default) =>
        Task.CompletedTask;
}