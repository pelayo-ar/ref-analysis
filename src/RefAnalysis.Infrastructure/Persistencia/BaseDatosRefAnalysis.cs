using Microsoft.EntityFrameworkCore;

namespace RefAnalysis.Infrastructure.Persistencia;

/// <summary>
/// Ubicación y migración de la base de datos local, fuera del directorio de instalación.
/// </summary>
public static class BaseDatosRefAnalysis
{
    public const string NombreArchivo = "refanalysis.db";

    public static string RutaPorDefecto()
    {
        var carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RefAnalysis");

        return Path.Combine(carpeta, NombreArchivo);
    }

    /// <summary>
    /// Devuelve la ruta por defecto y crea su carpeta si todavía no existe.
    /// </summary>
    public static string PrepararRutaPorDefecto()
    {
        var ruta = RutaPorDefecto();
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)
            ?? throw new InvalidOperationException("No se puede determinar la carpeta de datos."));
        return ruta;
    }

    public static async Task MigrarAsync(string rutaArchivo)
    {
        var carpeta = Path.GetDirectoryName(rutaArchivo)
            ?? throw new ArgumentException("La ruta debe incluir una carpeta.", nameof(rutaArchivo));
        Directory.CreateDirectory(carpeta);

        var opciones = new DbContextOptionsBuilder<RefAnalysisDbContext>()
            .UseSqlite($"Data Source={rutaArchivo}")
            .Options;

        await using var contexto = new RefAnalysisDbContext(opciones);
        await contexto.Database.MigrateAsync();

        // Rellenamos las claves de las filas anteriores a la columna. Si ya están completas, no hace nada.
        await contexto.CompletarClavesNombreAsync();
    }
}