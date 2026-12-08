using System.Globalization;
using System.Text;

namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Forma comparable de un nombre: sin distinguir mayúsculas (también con Ñ, Á, É…) y con espacios normalizados.
/// Las tildes cuentan: «Técnico» y «Tecnico» son nombres distintos.
/// </summary>
public static class ClaveNombre
{
    /// <summary>
    /// Orden alfabético en español, para que las listas se lean como un usuario de habla hispana espera.
    /// </summary>
    public static StringComparer Orden { get; } =
        StringComparer.Create(CultureInfo.GetCultureInfo("es-ES"), ignoreCase: true);

    public static string De(string nombre)
    {
        var espaciadoNormal = string.Join(' ', nombre.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return espaciadoNormal.Normalize(NormalizationForm.FormC).ToUpper(CultureInfo.InvariantCulture);
    }
}