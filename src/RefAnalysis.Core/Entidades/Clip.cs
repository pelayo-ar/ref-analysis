using RefAnalysis.Core.Estados;

namespace RefAnalysis.Core.Entidades;

/// <summary>
/// Vídeo analizado. En el MVP un archivo equivale a un clip y a una acción.
/// La identidad es un UUID; la huella SHA-256 identifica el contenido exacto,
/// y el nombre y la ruta pueden cambiar sin alterar el registro.
/// </summary>
public class Clip
{
    public Clip(string rutaOriginal, DateTimeOffset creadoEn)
    {
        if (string.IsNullOrWhiteSpace(rutaOriginal))
        {
            throw new ArgumentException("La ruta del vídeo no puede estar vacía.", nameof(rutaOriginal));
        }

        var ruta = rutaOriginal.Trim();
        var nombre = Path.GetFileName(ruta);

        // Una ruta como «D:\Videos\» no apunta a ningún archivo.
        if (string.IsNullOrEmpty(nombre))
        {
            throw new ArgumentException("La ruta debe apuntar a un archivo.", nameof(rutaOriginal));
        }

        Id = Guid.NewGuid();
        RutaOriginal = ruta;
        NombreOriginal = nombre;
        RutaActual = ruta;
        NombreActual = nombre;
        EstadoDeClasificacion = EstadoClasificacion.SinClasificar;
        EstadoDeHuella = EstadoHuella.Pendiente;
        PartidoId = null;
        CreadoEn = creadoEn;
        ActualizadoEn = creadoEn;
    }

    public Guid Id { get; }

    public string RutaOriginal { get; }

    public string NombreOriginal { get; }

    public string RutaActual { get; private set; }

    public string NombreActual { get; private set; }

    public string? ContenidoSha256 { get; private set; }

    public EstadoHuella EstadoDeHuella { get; private set; }

    public EstadoClasificacion EstadoDeClasificacion { get; private set; }

    public Guid? PartidoId { get; private set; }

    public DateTimeOffset CreadoEn { get; }

    public DateTimeOffset ActualizadoEn { get; private set; }

    public void CambiarEstado(EstadoClasificacion nuevoEstado, DateTimeOffset cuando)
    {
        EstadoDeClasificacion = nuevoEstado;
        ActualizadoEn = cuando;
    }

    public void AsociarPartido(Guid? partidoId, DateTimeOffset cuando)
    {
        PartidoId = partidoId;
        ActualizadoEn = cuando;
    }

    public void IniciarCalculoHuella(DateTimeOffset cuando)
    {
        EstadoDeHuella = EstadoHuella.Calculando;
        ActualizadoEn = cuando;
    }

    public void AsignarHuella(string sha256, DateTimeOffset cuando)
    {
        // Rechazamos la huella antes de tocar el estado, para no dejar el clip a medias.
        if (!EsSha256Valido(sha256))
        {
            throw new ArgumentException("La huella debe ser un SHA-256 en hexadecimal de 64 caracteres.", nameof(sha256));
        }

        ContenidoSha256 = sha256.ToLowerInvariant();
        EstadoDeHuella = EstadoHuella.Calculado;
        ActualizadoEn = cuando;
    }

    public void RegistrarErrorHuella(DateTimeOffset cuando)
    {
        EstadoDeHuella = EstadoHuella.Error;
        ActualizadoEn = cuando;
    }

    private static bool EsSha256Valido(string? valor) =>
        valor is { Length: 64 } && valor.All(Uri.IsHexDigit);
}
