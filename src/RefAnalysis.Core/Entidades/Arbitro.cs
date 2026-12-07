namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Árbitro del catálogo. La federación y la categoría son opcionales;
/// el historial de categorías queda pendiente de diseño.
/// </summary>
public class Arbitro : ElementoCatalogo
{
    public Arbitro(string nombre, string? apellidos = null, Guid? federacionId = null, Guid? categoriaId = null)
        : base(nombre)
    {
        Apellidos = NormalizarOpcional(apellidos);
        FederacionId = federacionId;
        CategoriaId = categoriaId;
    }

    public string? Apellidos { get; private set; }

    public Guid? FederacionId { get; private set; }

    public Guid? CategoriaId { get; private set; }

    public void AsignarFederacion(Guid? federacionId) => FederacionId = federacionId;

    public void AsignarCategoria(Guid? categoriaId) => CategoriaId = categoriaId;

    private static string? NormalizarOpcional(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
