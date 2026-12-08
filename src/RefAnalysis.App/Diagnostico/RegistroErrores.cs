using RefAnalysis.Infrastructure.Persistencia;
using System.IO;

namespace RefAnalysis.App.Diagnostico;

/// <summary>
/// Guarda los errores no controlados junto a la base de datos, para poder revisarlos después.
/// </summary>
public static class RegistroErrores
{
    public static string RutaFichero =>
        Path.Combine(Path.GetDirectoryName(BaseDatosRefAnalysis.RutaPorDefecto())!, "errores.log");

    public static void Registrar(Exception ex)
    {
        try
        {
            File.AppendAllText(
                RutaFichero,
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (Exception fallo) when (fallo is IOException or UnauthorizedAccessException)
        {
            // Si tampoco podemos escribir el registro, el cuadro de error sigue informando al usuario.
        }
    }
}