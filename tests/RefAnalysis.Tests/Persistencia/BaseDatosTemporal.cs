using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RefAnalysis.Infrastructure.Persistencia;

namespace RefAnalysis.Tests.Persistencia;

/// <summary>
/// Base de datos SQLite temporal para pruebas. Se borra al terminar.
/// </summary>
public sealed class BaseDatosTemporal : IDisposable
{
    private readonly string _ruta = Path.Combine(
        Path.GetTempPath(),
        $"refanalysis-test-{Guid.NewGuid():N}.db");

    private SqliteConnection? _conexion;

    public string Ruta => _ruta;

    public RefAnalysisDbContext CrearContexto()
    {
        _conexion ??= AbrirConexion();

        var opciones = new DbContextOptionsBuilder<RefAnalysisDbContext>()
            .UseSqlite(_conexion)
            .Options;

        return new RefAnalysisDbContext(opciones);
    }

    private SqliteConnection AbrirConexion()
    {
        var conexion = new SqliteConnection($"Data Source={_ruta}");
        conexion.Open();

        // Activamos las claves externas para que SQLite rechace referencias a registros inexistentes.
        using var pragma = conexion.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();

        return conexion;
    }

    public void Dispose()
    {
        _conexion?.Dispose();

        // Liberamos el archivo antes de borrarlo, porque Windows no permite borrar un archivo en uso.
        SqliteConnection.ClearAllPools();
        if (File.Exists(_ruta))
        {
            File.Delete(_ruta);
        }
    }
}