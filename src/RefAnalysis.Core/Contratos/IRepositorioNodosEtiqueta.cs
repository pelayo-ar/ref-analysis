using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Core.Contratos;

/// <summary>
/// Acceso a los nodos del árbol. El servicio trabaja con el árbol completo, que es pequeño.
/// </summary>
public interface IRepositorioNodosEtiqueta
{
    Task<IReadOnlyList<NodoEtiqueta>> ObtenerTodosAsync(CancellationToken ct = default);

    Task AgregarAsync(NodoEtiqueta nodo, CancellationToken ct = default);

    Task ActualizarAsync(IEnumerable<NodoEtiqueta> nodos, CancellationToken ct = default);
}