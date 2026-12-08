namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Nodo del árbol de etiquetas. Sin padre es una raíz. El orden es relativo a sus hermanos.
/// </summary>
public class NodoEtiqueta : ElementoCatalogo
{
    public NodoEtiqueta(string nombre, Guid? padreId = null, int orden = 0)
        : base(nombre)
    {
        PadreId = padreId;
        Orden = orden;
    }

    public Guid? PadreId { get; private set; }

    public int Orden { get; private set; }

    public void MoverA(Guid? padreId, int orden)
    {
        PadreId = padreId;
        Orden = orden;
    }

    public void AsignarOrden(int orden) => Orden = orden;
}