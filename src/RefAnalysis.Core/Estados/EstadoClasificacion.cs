namespace RefAnalysis.Core.Estados;

/// <summary>
/// Avance del trabajo del observador sobre un clip.
/// No describe la valoración de la decisión arbitral, que se modelará por separado.
/// </summary>
public enum EstadoClasificacion
{
    SinClasificar,
    Clasificado,
    Dudoso
}
