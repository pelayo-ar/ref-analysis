namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Tipos de dato que admite un atributo. Es un conjunto cerrado y técnico: lo dinámico son las definiciones, no los tipos.
/// </summary>
public enum TipoDato
{
    Texto,
    Numero,
    Fecha,
    SeleccionUnica,
    SeleccionMultiple,
    Booleano,
    Valoracion
}