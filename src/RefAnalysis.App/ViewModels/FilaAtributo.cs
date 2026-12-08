using RefAnalysis.Core.Entidades;

namespace RefAnalysis.App.ViewModels;

/// <summary>
/// Fila de la lista de atributos. Expone solo lectura, con los textos ya traducidos.
/// </summary>
public sealed class FilaAtributo(DefinicionAtributo definicion)
{
    public DefinicionAtributo Definicion { get; } = definicion;

    public Guid Id => Definicion.Id;

    public string Nombre => Definicion.Nombre;

    public string Tipo => EtiquetasAtributos.De(Definicion.Tipo);

    public string Ambito => EtiquetasAtributos.De(Definicion.Ambito);

    public bool Activo => Definicion.Activo;
}