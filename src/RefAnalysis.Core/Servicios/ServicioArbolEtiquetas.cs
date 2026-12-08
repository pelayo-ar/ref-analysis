using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Core.Servicios;

/// <summary>
/// Reglas del árbol de etiquetas: nombres únicos entre hermanos, sin ciclos y desactivación en cascada.
/// </summary>
public sealed class ServicioArbolEtiquetas(IRepositorioNodosEtiqueta repositorio)
{
    public Task<IReadOnlyList<NodoEtiqueta>> ObtenerTodosAsync(CancellationToken ct = default) =>
        repositorio.ObtenerTodosAsync(ct);

    public async Task<NodoEtiqueta> CrearAsync(string nombre, Guid? padreId, CancellationToken ct = default)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);

        if (padreId is { } idPadre)
        {
            Buscar(todos, idPadre);
        }

        var nodo = new NodoEtiqueta(nombre, padreId, SiguienteOrden(todos, padreId));
        ComprobarNombreLibre(todos, padreId, nodo.Nombre, Guid.Empty);

        await repositorio.AgregarAsync(nodo, ct);
        return nodo;
    }

    public async Task RenombrarAsync(Guid id, string nuevoNombre, CancellationToken ct = default)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);
        var nodo = Buscar(todos, id);

        // Validamos con una copia: si el nombre no vale, el nodo original no llega a cambiar.
        var propuesto = new NodoEtiqueta(nuevoNombre, nodo.PadreId, nodo.Orden);
        ComprobarNombreLibre(todos, nodo.PadreId, propuesto.Nombre, nodo.Id);

        nodo.Renombrar(propuesto.Nombre);
        await repositorio.ActualizarAsync([nodo], ct);
    }

    public async Task MoverAsync(Guid id, Guid? nuevoPadreId, CancellationToken ct = default)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);
        var nodo = Buscar(todos, id);

        if (nuevoPadreId == nodo.PadreId)
        {
            return;
        }

        if (nuevoPadreId is { } idDestino)
        {
            Buscar(todos, idDestino);

            if (EstaEnSubarbol(todos, idDestino, nodo.Id))
            {
                throw new OperacionArbolNoPermitidaException(
                    "No se puede mover un elemento dentro de sí mismo ni de sus descendientes.");
            }
        }

        ComprobarNombreLibre(todos, nuevoPadreId, nodo.Nombre, nodo.Id);
        nodo.MoverA(nuevoPadreId, SiguienteOrden(todos, nuevoPadreId));

        await repositorio.ActualizarAsync([nodo], ct);
    }

    public Task SubirAsync(Guid id, CancellationToken ct = default) =>
        IntercambiarConHermanoAsync(id, -1, ct);

    public Task BajarAsync(Guid id, CancellationToken ct = default) =>
        IntercambiarConHermanoAsync(id, 1, ct);

    public async Task ActivarAsync(Guid id, CancellationToken ct = default)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);
        var nodo = Buscar(todos, id);

        // Activar solo afecta al nodo: sus descendientes conservan su estado.
        nodo.Activar();
        await repositorio.ActualizarAsync([nodo], ct);
    }

    public async Task<int> ContarAfectadosAlDesactivarAsync(Guid id, CancellationToken ct = default)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);
        return Subarbol(todos, Buscar(todos, id)).Count(n => n.Activo);
    }

    public async Task<int> DesactivarAsync(Guid id, CancellationToken ct = default)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);
        var activos = Subarbol(todos, Buscar(todos, id)).Where(n => n.Activo).ToList();

        foreach (var nodo in activos)
        {
            nodo.Desactivar();
        }

        if (activos.Count > 0)
        {
            await repositorio.ActualizarAsync(activos, ct);
        }

        return activos.Count;
    }

    private async Task IntercambiarConHermanoAsync(Guid id, int desplazamiento, CancellationToken ct)
    {
        var todos = await repositorio.ObtenerTodosAsync(ct);
        var nodo = Buscar(todos, id);

        var hermanos = Hijos(todos, nodo.PadreId).ToList();
        var posicion = hermanos.IndexOf(nodo);
        var nuevaPosicion = posicion + desplazamiento;

        if (nuevaPosicion < 0 || nuevaPosicion >= hermanos.Count)
        {
            return;
        }

        // Reordenamos toda la lista de hermanos para no dejar empates en el orden.
        hermanos.RemoveAt(posicion);
        hermanos.Insert(nuevaPosicion, nodo);

        for (var i = 0; i < hermanos.Count; i++)
        {
            hermanos[i].AsignarOrden(i);
        }

        await repositorio.ActualizarAsync(hermanos, ct);
    }

    private static NodoEtiqueta Buscar(IEnumerable<NodoEtiqueta> todos, Guid id) =>
        todos.FirstOrDefault(n => n.Id == id)
        ?? throw new OperacionArbolNoPermitidaException("El elemento ya no existe. Actualice la lista.");

    private static IEnumerable<NodoEtiqueta> Hijos(IEnumerable<NodoEtiqueta> todos, Guid? padreId) =>
        todos
            .Where(n => n.PadreId == padreId)
            .OrderBy(n => n.Orden)
            .ThenBy(n => n.Nombre, StringComparer.OrdinalIgnoreCase);

    private static int SiguienteOrden(IEnumerable<NodoEtiqueta> todos, Guid? padreId) =>
        Hijos(todos, padreId).Select(n => n.Orden).DefaultIfEmpty(-1).Max() + 1;

    private static void ComprobarNombreLibre(
        IEnumerable<NodoEtiqueta> todos,
        Guid? padreId,
        string nombre,
        Guid idIgnorado)
    {
        var existente = Hijos(todos, padreId).FirstOrDefault(n =>
            n.Id != idIgnorado && string.Equals(n.Nombre, nombre, StringComparison.OrdinalIgnoreCase));

        if (existente is not null)
        {
            throw new NombreDuplicadoException(existente.Id, existente.Activo);
        }
    }

    /// <summary>
    /// Devuelve el nodo y todos sus descendientes. Recorremos por niveles, añadiendo hijos a la lista.
    /// </summary>
    private static List<NodoEtiqueta> Subarbol(IEnumerable<NodoEtiqueta> todos, NodoEtiqueta raiz)
    {
        var resultado = new List<NodoEtiqueta> { raiz };

        for (var i = 0; i < resultado.Count; i++)
        {
            var padreId = resultado[i].Id;
            resultado.AddRange(todos.Where(n => n.PadreId == padreId));
        }

        return resultado;
    }

    /// <summary>
    /// Subimos desde el candidato hasta la raíz. Si encontramos el nodo, el candidato es él mismo o un descendiente.
    /// </summary>
    private static bool EstaEnSubarbol(IEnumerable<NodoEtiqueta> todos, Guid candidatoId, Guid nodoId)
    {
        Guid? actual = candidatoId;

        while (actual is { } id)
        {
            if (id == nodoId)
            {
                return true;
            }

            actual = Buscar(todos, id).PadreId;
        }

        return false;
    }
}