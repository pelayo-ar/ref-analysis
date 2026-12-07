using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Estados;

namespace RefAnalysis.Tests.Dominio;

public class ClipTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 7, 10, 0, 0, TimeSpan.Zero);
    private const string HuellaValida = "E3B0C44298FC1C149AFBF4C8996FB92427AE41E4649B934CA495991B7852B855";

    [Fact]
    public void Crear_clip_toma_el_nombre_del_archivo_de_la_ruta()
    {
        var clip = new Clip(@"D:\Videos\Partido\accion_01.mp4", Ahora);

        Assert.Equal("accion_01.mp4", clip.NombreOriginal);
        Assert.Equal("accion_01.mp4", clip.NombreActual);
        Assert.Equal(@"D:\Videos\Partido\accion_01.mp4", clip.RutaOriginal);
        Assert.Equal(clip.RutaOriginal, clip.RutaActual);
    }

    [Fact]
    public void Crear_clip_nace_sin_clasificar_con_huella_pendiente_y_sin_partido()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);

        Assert.NotEqual(Guid.Empty, clip.Id);
        Assert.Equal(EstadoClasificacion.SinClasificar, clip.EstadoDeClasificacion);
        Assert.Equal(EstadoHuella.Pendiente, clip.EstadoDeHuella);
        Assert.Null(clip.ContenidoSha256);
        Assert.Null(clip.PartidoId);
        Assert.Equal(Ahora, clip.CreadoEn);
        Assert.Equal(Ahora, clip.ActualizadoEn);
    }

    [Fact]
    public void Crear_clip_con_ruta_vacia_lanza_excepcion()
    {
        Assert.Throws<ArgumentException>(() => new Clip("   ", Ahora));
    }

    [Fact]
    public void Crear_clip_con_ruta_de_carpeta_lanza_excepcion()
    {
        Assert.Throws<ArgumentException>(() => new Clip(@"D:\Videos\", Ahora));
    }

    [Fact]
    public void Cambiar_estado_actualiza_el_estado_y_la_fecha_de_modificacion()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);
        var despues = Ahora.AddMinutes(5);

        clip.CambiarEstado(EstadoClasificacion.Dudoso, despues);

        Assert.Equal(EstadoClasificacion.Dudoso, clip.EstadoDeClasificacion);
        Assert.Equal(despues, clip.ActualizadoEn);
        Assert.Equal(Ahora, clip.CreadoEn);
    }

    [Fact]
    public void Asignar_huella_valida_la_guarda_en_minusculas_y_marca_calculada()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);

        clip.AsignarHuella(HuellaValida, Ahora);

        Assert.Equal(HuellaValida.ToLowerInvariant(), clip.ContenidoSha256);
        Assert.Equal(EstadoHuella.Calculado, clip.EstadoDeHuella);
    }

    [Fact]
    public void Asignar_huella_demasiado_corta_lanza_excepcion_y_no_cambia_el_clip()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);

        Assert.Throws<ArgumentException>(() => clip.AsignarHuella("abc123", Ahora));

        Assert.Null(clip.ContenidoSha256);
        Assert.Equal(EstadoHuella.Pendiente, clip.EstadoDeHuella);
    }

    [Fact]
    public void Asignar_huella_con_caracteres_no_hexadecimales_lanza_excepcion()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);
        var noHexadecimal = new string('g', 64);

        Assert.Throws<ArgumentException>(() => clip.AsignarHuella(noHexadecimal, Ahora));
        Assert.Null(clip.ContenidoSha256);
    }

    [Fact]
    public void Registrar_error_de_huella_marca_el_estado_de_error()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);

        clip.RegistrarErrorHuella(Ahora);

        Assert.Equal(EstadoHuella.Error, clip.EstadoDeHuella);
        Assert.Null(clip.ContenidoSha256);
    }

    [Fact]
    public void Asociar_partido_admite_quitar_la_asociacion()
    {
        var clip = new Clip(@"D:\Videos\accion_01.mp4", Ahora);
        var partidoId = Guid.NewGuid();

        clip.AsociarPartido(partidoId, Ahora);
        Assert.Equal(partidoId, clip.PartidoId);

        clip.AsociarPartido(null, Ahora);
        Assert.Null(clip.PartidoId);
    }
}
