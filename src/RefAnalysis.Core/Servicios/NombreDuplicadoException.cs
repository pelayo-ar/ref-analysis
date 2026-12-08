namespace RefAnalysis.Core.Servicios;

/// <summary>
/// Se lanza cuando el nombre ya existe en el catálogo, esté activo o desactivado.
/// </summary>
public sealed class NombreDuplicadoException(Guid idExistente, bool estaActivo) : Exception(
    estaActivo
        ? "Ya existe un elemento con ese nombre."
        : "Ya existe un elemento desactivado con ese nombre. Puede reactivarlo en lugar de crear otro.")
{
    public Guid IdExistente { get; } = idExistente;

    public bool EstaActivo { get; } = estaActivo;
}