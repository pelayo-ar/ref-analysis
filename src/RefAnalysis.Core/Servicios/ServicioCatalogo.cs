using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Core.Servicios;

/// <summary>
/// Reglas comunes de los catálogos: nombres únicos dentro de cada catálogo y desactivación lógica.
/// </summary>
public sealed class ServicioCatalogo<T>(IRepositorioCatalogo<T> repositorio) where T : ElementoCatalogo
{
    public Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default) =>
        repositorio.ObtenerTodosAsync(ct);

    public async Task CrearAsync(T elemento, CancellationToken ct = default)
    {
        await ComprobarNombreLibreAsync(elemento.Nombre, elemento.Id, ct);
        await repositorio.AgregarAsync(elemento, ct);
    }

    public async Task RenombrarAsync(T elemento, string nuevoNombre, CancellationToken ct = default)
    {
        // Validamos y aplicamos el nombre en el dominio antes de comprobar duplicados.
        // Si la comprobación falla, el objeto queda modificado solo en memoria; la presentación debe recargar.
        elemento.Renombrar(nuevoNombre);
        await ComprobarNombreLibreAsync(elemento.Nombre, elemento.Id, ct);
        await repositorio.ActualizarAsync(elemento, ct);
    }

    public async Task CambiarActivoAsync(T elemento, bool activo, CancellationToken ct = default)
    {
        if (activo)
        {
            elemento.Activar();
        }
        else
        {
            elemento.Desactivar();
        }

        await repositorio.ActualizarAsync(elemento, ct);
    }

    private async Task ComprobarNombreLibreAsync(string nombre, Guid id, CancellationToken ct)
    {
        var existente = await repositorio.ObtenerPorNombreAsync(nombre, ct);

        // Un elemento puede conservar su propio nombre (por ejemplo, al cambiar solo mayúsculas).
        if (existente is not null && existente.Id != id)
        {
            throw new NombreDuplicadoException(existente.Id, existente.Activo);
        }
    }
}