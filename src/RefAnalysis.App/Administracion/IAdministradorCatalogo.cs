using RefAnalysis.Core.Entidades;

namespace RefAnalysis.App.Administracion;

/// <summary>
/// Operaciones de un catálogo sin conocer su tipo concreto, para que la pantalla sea común a todos.
/// </summary>
public interface IAdministradorCatalogo
{
    string Clave { get; }

    Task<IReadOnlyList<ElementoCatalogo>> ObtenerTodosAsync(CancellationToken ct = default);

    Task CrearAsync(string nombre, CancellationToken ct = default);

    Task RenombrarAsync(ElementoCatalogo elemento, string nuevoNombre, CancellationToken ct = default);

    Task CambiarActivoAsync(ElementoCatalogo elemento, bool activo, CancellationToken ct = default);
}