namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Opción de un atributo de selección. Su nombre es único dentro de su atributo.
/// </summary>
public class OpcionAtributo : ElementoCatalogo
{
    public OpcionAtributo(string nombre, Guid definicionId, int orden = 0)
        : base(nombre)
    {
        DefinicionId = definicionId;
        Orden = orden;
    }

    public Guid DefinicionId { get; }

    public int Orden { get; private set; }

    public void AsignarOrden(int orden) => Orden = orden;
}