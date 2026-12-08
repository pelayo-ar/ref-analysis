namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Definición de un atributo personalizado. Sus valores se guardarán por separado, en la fase de asignación.
/// </summary>
public class DefinicionAtributo : ElementoCatalogo
{
    public DefinicionAtributo(
        string nombre,
        TipoDato tipo,
        AmbitoAtributo ambito,
        string? descripcion = null,
        bool esObligatorio = false,
        bool permiteValoresPersonalizados = false,
        int orden = 0)
        : base(nombre)
    {
        Tipo = tipo;
        Ambito = ambito;
        Descripcion = NormalizarOpcional(descripcion);
        EsObligatorio = esObligatorio;
        PermiteValoresPersonalizados = permiteValoresPersonalizados;
        Orden = orden;
    }

    public TipoDato Tipo { get; }

    public AmbitoAtributo Ambito { get; }

    public string? Descripcion { get; private set; }

    public bool EsObligatorio { get; private set; }

    public bool PermiteValoresPersonalizados { get; private set; }

    public int Orden { get; private set; }

    public void ActualizarDatos(string? descripcion, bool esObligatorio, bool permiteValoresPersonalizados)
    {
        Descripcion = NormalizarOpcional(descripcion);
        EsObligatorio = esObligatorio;
        PermiteValoresPersonalizados = permiteValoresPersonalizados;
    }

    public void AsignarOrden(int orden) => Orden = orden;

    private static string? NormalizarOpcional(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}