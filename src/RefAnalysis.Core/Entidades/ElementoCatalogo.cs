namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Base de los elementos de catálogo. Se desactivan en lugar de borrarse
/// para no romper los análisis que ya los referencian.
/// </summary>
public abstract class ElementoCatalogo
{
    protected ElementoCatalogo(string nombre)
    {
        Id = Guid.NewGuid();
        Nombre = ValidarNombre(nombre);
        Activo = true;
    }

    public Guid Id { get; }

    public string Nombre { get; private set; }

    public bool Activo { get; private set; }

    public void Renombrar(string nuevoNombre) => Nombre = ValidarNombre(nuevoNombre);

    public void Activar() => Activo = true;

    public void Desactivar() => Activo = false;

    private static string ValidarNombre(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
        }

        return nombre.Trim();
    }
}
