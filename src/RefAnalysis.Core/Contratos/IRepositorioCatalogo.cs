using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Core.Contratos;

/// <summary>
/// Acceso a los elementos de un catálogo. Cada implementación abre un contexto corto por operación.
/// La comparación de nombres la define la implementación; en SQLite no distingue mayúsculas.
/// </summary>
public interface IRepositorioCatalogo<T> where T : ElementoCatalogo
{
    Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default);

    Task<T?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default);

    Task AgregarAsync(T elemento, CancellationToken ct = default);

    Task ActualizarAsync(T elemento, CancellationToken ct = default);
}