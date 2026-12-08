using System.Collections.ObjectModel;
using System.Data.Common;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;

namespace RefAnalysis.App.ViewModels;

public partial class AtributosViewModel : ObservableObject
{
    private readonly ServicioAtributos _servicio;
    private Guid _idReactivable;

    public AtributosViewModel(ServicioAtributos servicio)
    {
        _servicio = servicio;

        TiposDisponibles = Enum.GetValues<TipoDato>()
            .Select(t => new ElementoSeleccion<TipoDato>(t, EtiquetasAtributos.De(t)))
            .ToList();

        AmbitosDisponibles = Enum.GetValues<AmbitoAtributo>()
            .Select(a => new ElementoSeleccion<AmbitoAtributo>(a, EtiquetasAtributos.De(a)))
            .ToList();
    }

    public IReadOnlyList<ElementoSeleccion<TipoDato>> TiposDisponibles { get; }

    public IReadOnlyList<ElementoSeleccion<AmbitoAtributo>> AmbitosDisponibles { get; }

    public ObservableCollection<FilaAtributo> Definiciones { get; } = new();

    public ObservableCollection<OpcionAtributo> Opciones { get; } = new();

    [ObservableProperty]
    private FilaAtributo? _filaSeleccionada;

    [ObservableProperty]
    private OpcionAtributo? _opcionSeleccionada;

    // Alta de un atributo nuevo.
    [ObservableProperty]
    private string _nuevoNombre = string.Empty;

    [ObservableProperty]
    private TipoDato _nuevoTipo = TipoDato.Texto;

    [ObservableProperty]
    private AmbitoAtributo _nuevoAmbito = AmbitoAtributo.Clip;

    [ObservableProperty]
    private string _nuevaDescripcion = string.Empty;

    [ObservableProperty]
    private bool _nuevoEsObligatorio;

    [ObservableProperty]
    private bool _nuevoPermiteValores;

    // Edición del atributo seleccionado.
    [ObservableProperty]
    private string _nombreEditable = string.Empty;

    [ObservableProperty]
    private string _descripcionEditable = string.Empty;

    [ObservableProperty]
    private bool _esObligatorioEditable;

    [ObservableProperty]
    private bool _permiteValoresEditable;

    // Opciones del atributo seleccionado.
    [ObservableProperty]
    private bool _puedeAnadirOpciones;

    [ObservableProperty]
    private string _nuevaOpcion = string.Empty;

    [ObservableProperty]
    private string _nombreOpcionEditable = string.Empty;

    [ObservableProperty]
    private string _mensaje = string.Empty;

    [ObservableProperty]
    private bool _puedeReactivar;

    partial void OnFilaSeleccionadaChanged(FilaAtributo? value) => _ = CargarDetalleAsync(value);

    public async Task RecargarAsync()
    {
        // Guardamos la selección por identificador, porque los objetos se sustituyen al recargar.
        var seleccion = FilaSeleccionada?.Id;

        try
        {
            var definiciones = await _servicio.ObtenerDefinicionesAsync();

            Definiciones.Clear();
            foreach (var definicion in definiciones)
            {
                Definiciones.Add(new FilaAtributo(definicion));
            }

            FilaSeleccionada = Definiciones.FirstOrDefault(f => f.Id == seleccion);
        }
        catch (DbException)
        {
            Mensaje = "No se pudieron leer los datos de la base de datos.";
        }
    }

    [RelayCommand]
    private Task CrearAsync() => EjecutarAsync(async () =>
    {
        await _servicio.CrearDefinicionAsync(
            NuevoNombre, NuevoTipo, NuevoAmbito, NuevaDescripcion, NuevoEsObligatorio, NuevoPermiteValores);

        NuevoNombre = string.Empty;
        NuevaDescripcion = string.Empty;
        NuevoEsObligatorio = false;
        NuevoPermiteValores = false;
    });

    [RelayCommand]
    private Task RenombrarAsync() =>
        EjecutarConAtributoAsync(fila => _servicio.RenombrarDefinicionAsync(fila.Id, NombreEditable));

    [RelayCommand]
    private Task GuardarDatosAsync() =>
        EjecutarConAtributoAsync(fila => _servicio.ActualizarDatosDefinicionAsync(
            fila.Id, DescripcionEditable, EsObligatorioEditable, PermiteValoresEditable));

    [RelayCommand]
    private Task ActivarAtributoAsync() =>
        EjecutarConAtributoAsync(fila => _servicio.CambiarActivoDefinicionAsync(fila.Id, true));

    [RelayCommand]
    private Task DesactivarAtributoAsync() =>
        EjecutarConAtributoAsync(fila => _servicio.CambiarActivoDefinicionAsync(fila.Id, false));

    [RelayCommand]
    private Task AnadirOpcionAsync() => EjecutarConAtributoAsync(async fila =>
    {
        await _servicio.AnadirOpcionAsync(fila.Id, NuevaOpcion);
        NuevaOpcion = string.Empty;
    });

    [RelayCommand]
    private Task RenombrarOpcionAsync() =>
        EjecutarConOpcionAsync(opcion => _servicio.RenombrarOpcionAsync(opcion.Id, NombreOpcionEditable));

    [RelayCommand]
    private Task ActivarOpcionAsync() =>
        EjecutarConOpcionAsync(opcion => _servicio.CambiarActivoOpcionAsync(opcion.Id, true));

    [RelayCommand]
    private Task DesactivarOpcionAsync() =>
        EjecutarConOpcionAsync(opcion => _servicio.CambiarActivoOpcionAsync(opcion.Id, false));

    [RelayCommand]
    private Task ReactivarExistenteAsync() => EjecutarAsync(async () =>
    {
        // El duplicado puede ser un atributo o una opción. Lo buscamos en la lista de atributos primero.
        if (Definiciones.Any(f => f.Id == _idReactivable))
        {
            await _servicio.CambiarActivoDefinicionAsync(_idReactivable, true);
        }
        else
        {
            await _servicio.CambiarActivoOpcionAsync(_idReactivable, true);
        }
    });

    private async Task CargarDetalleAsync(FilaAtributo? fila)
    {
        Opciones.Clear();
        OpcionSeleccionada = null;

        if (fila is null)
        {
            PuedeAnadirOpciones = false;
            return;
        }

        var definicion = fila.Definicion;
        NombreEditable = definicion.Nombre;
        DescripcionEditable = definicion.Descripcion ?? string.Empty;
        EsObligatorioEditable = definicion.EsObligatorio;
        PermiteValoresEditable = definicion.PermiteValoresPersonalizados;
        PuedeAnadirOpciones = definicion.Tipo is TipoDato.SeleccionUnica or TipoDato.SeleccionMultiple;

        try
        {
            var opciones = await _servicio.ObtenerOpcionesAsync(definicion.Id);
            foreach (var opcion in opciones)
            {
                Opciones.Add(opcion);
            }
        }
        catch (DbException)
        {
            Mensaje = "No se pudieron leer las opciones del atributo.";
        }
    }

    private Task EjecutarConAtributoAsync(Func<FilaAtributo, Task> operacion)
    {
        if (FilaSeleccionada is not { } fila)
        {
            Mensaje = "Seleccione un atributo de la lista.";
            return Task.CompletedTask;
        }

        return EjecutarAsync(() => operacion(fila));
    }

    private Task EjecutarConOpcionAsync(Func<OpcionAtributo, Task> operacion)
    {
        if (OpcionSeleccionada is not { } opcion)
        {
            Mensaje = "Seleccione una opción de la lista.";
            return Task.CompletedTask;
        }

        return EjecutarAsync(() => operacion(opcion));
    }

    private async Task EjecutarAsync(Func<Task> operacion)
    {
        Mensaje = string.Empty;
        PuedeReactivar = false;

        try
        {
            await operacion();
        }
        catch (NombreDuplicadoException ex)
        {
            Mensaje = ex.Message;
            _idReactivable = ex.IdExistente;
            PuedeReactivar = !ex.EstaActivo;
        }
        catch (OperacionAtributoNoPermitidaException ex)
        {
            Mensaje = ex.Message;
        }
        catch (ArgumentException)
        {
            // Solo la validación de nombre vacío llega aquí. Evitamos el texto técnico que .NET añade.
            Mensaje = "El nombre no puede estar vacío.";
        }
        catch (DbUpdateException)
        {
            Mensaje = "No se pudo guardar el cambio en la base de datos.";
        }
        finally
        {
            // Recargamos también tras un error, para que la lista refleje la base de datos.
            await RecargarAsync();
        }
    }
}