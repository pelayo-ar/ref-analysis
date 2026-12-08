using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Tests.Servicios;

/// <summary>
/// Repositorio en memoria del árbol. Guarda las mismas instancias, así que los cambios se ven sin persistir.
/// </summary>
internal sealed class RepositorioNodosEnMemoria : IRepositorioNodosEtiqueta
{
    private readonly List<NodoEtiqueta> _nodos = [];

    public Task<IReadOnlyList<NodoEtiqueta>> ObtenerTodosAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<NodoEtiqueta>>(_nodos.ToList());

    public Task AgregarAsync(NodoEtiqueta nodo, CancellationToken ct = default)
    {
        _nodos.Add(nodo);
        return Task.CompletedTask;
    }

    public Task ActualizarAsync(IEnumerable<NodoEtiqueta> nodos, CancellationToken ct = default) =>
        Task.CompletedTask;
}