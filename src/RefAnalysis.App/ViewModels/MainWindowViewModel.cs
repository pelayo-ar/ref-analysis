using System.Collections.ObjectModel;
using System.Data.Common;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using RefAnalysis.App.Administracion;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;

namespace RefAnalysis.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly IReadOnlyList<IAdministradorCatalogo> _catalogos;
    private Guid _idReactivable;

    public MainWindowViewModel(IEnumerable<IAdministradorCatalogo> catalogos)
    {
        _catalogos = catalogos.ToList();
    }

    public ObservableCollection<ElementoCatalogo> Elementos { get; } = new();

    [ObservableProperty]
    private IAdministradorCatalogo? _catalogoActual;

    [ObservableProperty]
    private ElementoCatalogo? _elementoSeleccionado;

    [ObservableProperty]
    private string _nuevoNombre = string.Empty;

    [ObservableProperty]
    private string _mensaje = string.Empty;

    [ObservableProperty]
    private bool _puedeReactivar;

    [RelayCommand]
    private async Task AbrirCatalogoAsync(string clave)
    {
        CatalogoActual = _catalogos.First(c => c.Clave == clave);
        ElementoSeleccionado = null;
        Mensaje = string.Empty;
        PuedeReactivar = false;
        await RecargarAsync();
    }

    [RelayCommand]
    private Task CrearAsync() => EjecutarAsync(async catalogo =>
    {
        await catalogo.CrearAsync(NuevoNombre);
        NuevoNombre = string.Empty;
    });

    [RelayCommand]
    private Task RenombrarAsync() => EjecutarAsync(async catalogo =>
    {
        if (ElementoSeleccionado is { } elemento)
        {
            await catalogo.RenombrarAsync(elemento, NuevoNombre);
            NuevoNombre = string.Empty;
        }
        else
        {
            Mensaje = "Seleccione un elemento de la lista.";
        }
    });

    [RelayCommand]
    private Task ActivarAsync() => CambiarEstadoAsync(true);

    [RelayCommand]
    private Task DesactivarAsync() => CambiarEstadoAsync(false);

    [RelayCommand]
    private Task ReactivarAsync() => EjecutarAsync(async catalogo =>
    {
        if (Elementos.FirstOrDefault(e => e.Id == _idReactivable) is { } existente)
        {
            await catalogo.CambiarActivoAsync(existente, true);
        }
    });

    private Task CambiarEstadoAsync(bool activo) => EjecutarAsync(async catalogo =>
    {
        if (ElementoSeleccionado is { } elemento)
        {
            await catalogo.CambiarActivoAsync(elemento, activo);
        }
        else
        {
            Mensaje = "Seleccione un elemento de la lista.";
        }
    });

    private async Task EjecutarAsync(Func<IAdministradorCatalogo, Task> operacion)
    {
        if (CatalogoActual is not { } catalogo)
        {
            return;
        }

        Mensaje = string.Empty;
        PuedeReactivar = false;

        try
        {
            await operacion(catalogo);
        }
        catch (NombreDuplicadoException ex)
        {
            Mensaje = ex.Message;
            _idReactivable = ex.IdExistente;
            PuedeReactivar = !ex.EstaActivo;
        }
        catch (ArgumentException)
        {
            // Solo la validación de nombre vacío lanza esta excepción aquí. Evitamos mostrar
            // el texto técnico que .NET añade al mensaje.
            Mensaje = "El nombre no puede estar vacío.";
        }
        catch (DbUpdateException)
        {
            Mensaje = "No se pudo guardar el cambio en la base de datos.";
        }
        finally
        {
            // Recargamos siempre, también tras un error, para que la lista refleje la base de datos.
            await RecargarAsync();
        }
    }

    private async Task RecargarAsync()
    {
        // Guardamos la selección por identificador, porque los objetos se sustituyen al recargar.
        var seleccionado = ElementoSeleccionado?.Id;
        Elementos.Clear();

        if (CatalogoActual is null)
        {
            return;
        }

        try
        {
            var elementos = await CatalogoActual.ObtenerTodosAsync();
            foreach (var elemento in elementos)
            {
                Elementos.Add(elemento);
            }

            ElementoSeleccionado = Elementos.FirstOrDefault(e => e.Id == seleccionado);
        }
        catch (DbException)
        {
            Mensaje = "No se pudieron leer los datos de la base de datos.";
        }
    }
}