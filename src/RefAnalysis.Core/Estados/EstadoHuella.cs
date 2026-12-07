namespace RefAnalysis.Core.Estados;

/// <summary>
/// Progreso del cálculo de la huella SHA-256 del contenido del vídeo.
/// </summary>
public enum EstadoHuella
{
    Pendiente,
    Calculando,
    Calculado,
    Error
}
