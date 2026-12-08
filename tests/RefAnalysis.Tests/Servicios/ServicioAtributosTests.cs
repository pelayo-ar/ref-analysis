using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;
using Xunit;

namespace RefAnalysis.Tests.Servicios;

public sealed class ServicioAtributosTests
{
    private readonly ServicioAtributos _servicio = new(new RepositorioAtributosEnMemoria());

    [Fact]
    public async Task CrearDefinicionGuardaTipoYAmbito()
    {
        await _servicio.CrearDefinicionAsync("Temporada", TipoDato.Texto, AmbitoAtributo.Partido);

        var definiciones = await _servicio.ObtenerDefinicionesAsync();

        Assert.Single(definiciones);
        Assert.Equal(TipoDato.Texto, definiciones[0].Tipo);
        Assert.Equal(AmbitoAtributo.Partido, definiciones[0].Ambito);
    }

    [Fact]
    public async Task NombreRepetidoEnCualquierAmbitoSeRechaza()
    {
        await Crear("Temporada", TipoDato.Texto, AmbitoAtributo.Partido);

        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => Crear("temporada", TipoDato.Numero, AmbitoAtributo.Clip));
    }

    [Fact]
    public async Task NombresConTildeSeAceptanComoDistintos()
    {
        await Crear("Año", TipoDato.Texto, AmbitoAtributo.Partido);
        await Crear("Ano", TipoDato.Texto, AmbitoAtributo.Partido);

        var definiciones = await _servicio.ObtenerDefinicionesAsync();

        Assert.Equal(2, definiciones.Count);
    }

    [Fact]
    public async Task ValoracionCreaLasOpcionesFijas()
    {
        var definicion = await Crear("Decisión", TipoDato.Valoracion, AmbitoAtributo.Clip);

        var opciones = await _servicio.ObtenerOpcionesAsync(definicion.Id);

        Assert.Equal(new[] { "Correcta", "Incorrecta", "Dudosa" }, opciones.Select(o => o.Nombre));
    }

    [Fact]
    public async Task ValoracionConValoresPersonalizadosSeRechaza()
    {
        await Assert.ThrowsAsync<OperacionAtributoNoPermitidaException>(
            () => _servicio.CrearDefinicionAsync(
                "Decisión",
                TipoDato.Valoracion,
                AmbitoAtributo.Clip,
                permiteValoresPersonalizados: true));
    }

    [Fact]
    public async Task AnadirOpcionAUnAtributoDeTextoSeRechaza()
    {
        var definicion = await Crear("Comentario", TipoDato.Texto, AmbitoAtributo.Clip);

        await Assert.ThrowsAsync<OperacionAtributoNoPermitidaException>(
            () => _servicio.AnadirOpcionAsync(definicion.Id, "Algo"));
    }

    [Fact]
    public async Task AnadirOpcionAUnaSeleccionFunciona()
    {
        var definicion = await Crear("Equipación", TipoDato.SeleccionUnica, AmbitoAtributo.Clip);

        await _servicio.AnadirOpcionAsync(definicion.Id, "Local");

        var opciones = await _servicio.ObtenerOpcionesAsync(definicion.Id);
        Assert.Single(opciones);
        Assert.Equal("Local", opciones[0].Nombre);
    }

    [Fact]
    public async Task OpcionRepetidaEnElMismoAtributoSeRechazaSinDistinguirMayusculas()
    {
        var definicion = await Crear("Equipación", TipoDato.SeleccionMultiple, AmbitoAtributo.Clip);
        await _servicio.AnadirOpcionAsync(definicion.Id, "Sí");

        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.AnadirOpcionAsync(definicion.Id, "sí"));
    }

    [Fact]
    public async Task MismaOpcionEnOtroAtributoSePermite()
    {
        var primero = await Crear("Primera", TipoDato.SeleccionUnica, AmbitoAtributo.Clip);
        var segundo = await Crear("Segunda", TipoDato.SeleccionUnica, AmbitoAtributo.Clip);
        await _servicio.AnadirOpcionAsync(primero.Id, "Sí");

        await _servicio.AnadirOpcionAsync(segundo.Id, "Sí");

        Assert.Single(await _servicio.ObtenerOpcionesAsync(segundo.Id));
    }

    [Fact]
    public async Task RenombrarDefinicionARepetidaNoLaModifica()
    {
        await Crear("Alfa", TipoDato.Texto, AmbitoAtributo.Clip);
        var beta = await Crear("Beta", TipoDato.Texto, AmbitoAtributo.Clip);

        await Assert.ThrowsAsync<NombreDuplicadoException>(
            () => _servicio.RenombrarDefinicionAsync(beta.Id, "alfa"));

        Assert.Equal("Beta", beta.Nombre);
    }

    [Fact]
    public async Task DesactivarDefinicionLaMarcaComoInactiva()
    {
        var definicion = await Crear("Temporada", TipoDato.Texto, AmbitoAtributo.Partido);

        await _servicio.CambiarActivoDefinicionAsync(definicion.Id, false);

        var definiciones = await _servicio.ObtenerDefinicionesAsync();
        Assert.False(definiciones.Single().Activo);
    }

    [Fact]
    public async Task ActualizarDatosDeValoracionNoPermiteValoresPersonalizados()
    {
        var definicion = await Crear("Decisión", TipoDato.Valoracion, AmbitoAtributo.Clip);

        await Assert.ThrowsAsync<OperacionAtributoNoPermitidaException>(
            () => _servicio.ActualizarDatosDefinicionAsync(
                definicion.Id,
                descripcion: null,
                esObligatorio: false,
                permiteValoresPersonalizados: true));
    }

    private Task<DefinicionAtributo> Crear(string nombre, TipoDato tipo, AmbitoAtributo ambito) =>
        _servicio.CrearDefinicionAsync(nombre, tipo, ambito);
}