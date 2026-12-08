using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Tests.Servicios;

/// <summary>
/// Repositorio en memoria para probar las reglas del servicio sin base de datos.
/// Usa la misma clave comparable que la implementación real.
/// </summary>
internal sealed class RepositorioEnMemoria<T> : IRepositorioCatalogo<T> where T : ElementoCatalogo
{
    private readonly List<T> _elementos = [];

    public Task<IReadOnlyList<T>> ObtenerTodosAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<T>>(_elementos.ToList());

    public Task<T?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default)
    {
        var clave = ClaveNombre.De(nombre);
        return Task.FromResult(_elementos.FirstOrDefault(e => ClaveNombre.De(e.Nombre) == clave));
    }

    public Task AgregarAsync(T elemento, CancellationToken ct = default)
    {
        _elementos.Add(elemento);
        return Task.CompletedTask;
    }

    // El objeto ya está en la lista, así que basta con que la referencia sea la misma.
    public Task ActualizarAsync(T elemento, CancellationToken ct = default) => Task.CompletedTask;
}