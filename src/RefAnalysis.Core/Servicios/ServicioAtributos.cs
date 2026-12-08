using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Core.Servicios;

/// <summary>
/// Reglas de los atributos: nombres únicos en toda la aplicación, tipo fijo,
/// opciones únicas dentro de cada atributo y valoraciones con opciones fijas.
/// </summary>
public sealed class ServicioAtributos(IRepositorioAtributos repositorio)
{
    public Task<IReadOnlyList<DefinicionAtributo>> ObtenerDefinicionesAsync(CancellationToken ct = default) =>
        repositorio.ObtenerDefinicionesAsync(ct);

    public async Task<IReadOnlyList<OpcionAtributo>> ObtenerOpcionesAsync(
        Guid definicionId,
        CancellationToken ct = default)
    {
        var todas = await repositorio.ObtenerOpcionesAsync(ct);

        return todas
            .Where(o => o.DefinicionId == definicionId)
            .OrderBy(o => o.Orden)
            .ThenBy(o => o.Nombre, ClaveNombre.Orden)
            .ToList();
    }

    public async Task<DefinicionAtributo> CrearDefinicionAsync(
        string nombre,
        TipoDato tipo,
        AmbitoAtributo ambito,
        string? descripcion = null,
        bool esObligatorio = false,
        bool permiteValoresPersonalizados = false,
        CancellationToken ct = default)
    {
        ComprobarCoherencia(tipo, permiteValoresPersonalizados);

        var definiciones = await repositorio.ObtenerDefinicionesAsync(ct);
        var definicion = new DefinicionAtributo(
            nombre,
            tipo,
            ambito,
            descripcion,
            esObligatorio,
            permiteValoresPersonalizados,
            OrdenSiguiente(definiciones.Select(d => d.Orden)));

        ComprobarNombreLibre(definiciones, definicion.Nombre, Guid.Empty);
        await repositorio.AgregarDefinicionAsync(definicion, ct);

        if (tipo == TipoDato.Valoracion)
        {
            // Las opciones de una valoración son fijas: las creamos junto con el atributo.
            var opciones = new[] { "Correcta", "Incorrecta", "Dudosa" }
                .Select((texto, orden) => new OpcionAtributo(texto, definicion.Id, orden))
                .ToList();
            await repositorio.AgregarOpcionesAsync(opciones, ct);
        }

        return definicion;
    }

    public async Task RenombrarDefinicionAsync(Guid id, string nuevoNombre, CancellationToken ct = default)
    {
        var definiciones = await repositorio.ObtenerDefinicionesAsync(ct);
        var definicion = Buscar(definiciones, id);

        // Validamos con una copia: si el nombre no vale, la definición original no llega a cambiar.
        var propuesta = new DefinicionAtributo(nuevoNombre, definicion.Tipo, definicion.Ambito);
        ComprobarNombreLibre(definiciones, propuesta.Nombre, definicion.Id);

        definicion.Renombrar(propuesta.Nombre);
        await repositorio.ActualizarDefinicionAsync(definicion, ct);
    }

    public async Task ActualizarDatosDefinicionAsync(
        Guid id,
        string? descripcion,
        bool esObligatorio,
        bool permiteValoresPersonalizados,
        CancellationToken ct = default)
    {
        var definiciones = await repositorio.ObtenerDefinicionesAsync(ct);
        var definicion = Buscar(definiciones, id);

        ComprobarCoherencia(definicion.Tipo, permiteValoresPersonalizados);
        definicion.ActualizarDatos(descripcion, esObligatorio, permiteValoresPersonalizados);

        await repositorio.ActualizarDefinicionAsync(definicion, ct);
    }

    public async Task CambiarActivoDefinicionAsync(Guid id, bool activo, CancellationToken ct = default)
    {
        var definiciones = await repositorio.ObtenerDefinicionesAsync(ct);
        var definicion = Buscar(definiciones, id);

        if (activo)
        {
            definicion.Activar();
        }
        else
        {
            definicion.Desactivar();
        }

        await repositorio.ActualizarDefinicionAsync(definicion, ct);
    }

    public async Task<OpcionAtributo> AnadirOpcionAsync(Guid definicionId, string nombre, CancellationToken ct = default)
    {
        var definiciones = await repositorio.ObtenerDefinicionesAsync(ct);
        var definicion = Buscar(definiciones, definicionId);
        ComprobarPermiteOpcionesPersonalizadas(definicion.Tipo);

        var todas = await repositorio.ObtenerOpcionesAsync(ct);
        var propias = todas.Where(o => o.DefinicionId == definicionId).ToList();

        var opcion = new OpcionAtributo(nombre, definicionId, OrdenSiguiente(propias.Select(o => o.Orden)));
        ComprobarNombreLibre(propias, opcion.Nombre, Guid.Empty);

        await repositorio.AgregarOpcionesAsync([opcion], ct);
        return opcion;
    }

    public async Task RenombrarOpcionAsync(Guid opcionId, string nuevoNombre, CancellationToken ct = default)
    {
        var definiciones = await repositorio.ObtenerDefinicionesAsync(ct);
        var todas = await repositorio.ObtenerOpcionesAsync(ct);

        var opcion = Buscar(todas, opcionId);
        ComprobarPermiteOpcionesPersonalizadas(Buscar(definiciones, opcion.DefinicionId).Tipo);

        var propuesta = new OpcionAtributo(nuevoNombre, opcion.DefinicionId);
        ComprobarNombreLibre(
            todas.Where(o => o.DefinicionId == opcion.DefinicionId),
            propuesta.Nombre,
            opcion.Id);

        opcion.Renombrar(propuesta.Nombre);
        await repositorio.ActualizarOpcionesAsync([opcion], ct);
    }

    public async Task CambiarActivoOpcionAsync(Guid opcionId, bool activo, CancellationToken ct = default)
    {
        var todas = await repositorio.ObtenerOpcionesAsync(ct);
        var opcion = Buscar(todas, opcionId);

        if (activo)
        {
            opcion.Activar();
        }
        else
        {
            opcion.Desactivar();
        }

        await repositorio.ActualizarOpcionesAsync([opcion], ct);
    }

    private static void ComprobarCoherencia(TipoDato tipo, bool permiteValoresPersonalizados)
    {
        if (tipo == TipoDato.Valoracion && permiteValoresPersonalizados)
        {
            throw new OperacionAtributoNoPermitidaException(
                "Un atributo de valoración tiene opciones fijas y no admite valores personalizados.");
        }
    }

    private static void ComprobarPermiteOpcionesPersonalizadas(TipoDato tipo)
    {
        if (tipo is not (TipoDato.SeleccionUnica or TipoDato.SeleccionMultiple))
        {
            throw new OperacionAtributoNoPermitidaException(
                "Este tipo de atributo no admite opciones personalizadas.");
        }
    }

    private static void ComprobarNombreLibre<T>(IEnumerable<T> existentes, string nombre, Guid idIgnorado)
        where T : ElementoCatalogo
    {
        var clave = ClaveNombre.De(nombre);
        var existente = existentes.FirstOrDefault(e =>
            e.Id != idIgnorado && ClaveNombre.De(e.Nombre) == clave);

        if (existente is not null)
        {
            throw new NombreDuplicadoException(existente.Id, existente.Activo);
        }
    }

    private static T Buscar<T>(IEnumerable<T> elementos, Guid id) where T : ElementoCatalogo =>
        elementos.FirstOrDefault(e => e.Id == id)
        ?? throw new OperacionAtributoNoPermitidaException("El elemento ya no existe. Actualice la lista.");

    private static int OrdenSiguiente(IEnumerable<int> ordenes) =>
        ordenes.DefaultIfEmpty(-1).Max() + 1;
}