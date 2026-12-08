using RefAnalysis.Core.Entidades;

namespace RefAnalysis.App.ViewModels;

/// <summary>
/// Textos en español de los tipos y ámbitos de atributo. Así la interfaz no muestra nombres técnicos.
/// </summary>
public static class EtiquetasAtributos
{
    public static string De(TipoDato tipo) => tipo switch
    {
        TipoDato.Texto => "Texto libre",
        TipoDato.Numero => "Número",
        TipoDato.Fecha => "Fecha",
        TipoDato.SeleccionUnica => "Lista desplegable",
        TipoDato.SeleccionMultiple => "Selección múltiple",
        TipoDato.Booleano => "Sí / no",
        TipoDato.Valoracion => "Valoración (correcta, incorrecta, dudosa)",
        _ => tipo.ToString()
    };

    public static string De(AmbitoAtributo ambito) => ambito switch
    {
        AmbitoAtributo.Clip => "Clip",
        AmbitoAtributo.Partido => "Partido",
        AmbitoAtributo.Arbitro => "Árbitro",
        _ => ambito.ToString()
    };
}