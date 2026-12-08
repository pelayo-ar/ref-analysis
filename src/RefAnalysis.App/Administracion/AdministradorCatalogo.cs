using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;

namespace RefAnalysis.App.Administracion;

/// <summary>
/// Adapta un catálogo tipado a la interfaz no genérica que usa la pantalla.
/// </summary>
public sealed class AdministradorCatalogo<T>(
    ServicioCatalogo<T> servicio,
    string clave,
    Func<string, T> crear) : IAdministradorCatalogo
    where T : ElementoCatalogo
{
    public string Clave { get; } = clave;

    public async Task<IReadOnlyList<ElementoCatalogo>> ObtenerTodosAsync(CancellationToken ct = default) =>
        await servicio.ObtenerTodosAsync(ct);

    public async Task CrearAsync(string nombre, CancellationToken ct = default) =>
        await servicio.CrearAsync(crear(nombre), ct);

    public async Task RenombrarAsync(ElementoCatalogo elemento, string nuevoNombre, CancellationToken ct = default) =>
        await servicio.RenombrarAsync((T)elemento, nuevoNombre, ct);

    public async Task CambiarActivoAsync(ElementoCatalogo elemento, bool activo, CancellationToken ct = default) =>
        await servicio.CambiarActivoAsync((T)elemento, activo, ct);
}