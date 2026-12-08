using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RefAnalysis.App.Administracion;
using RefAnalysis.App.Diagnostico;
using RefAnalysis.App.ViewModels;
using RefAnalysis.App.Vistas;
using RefAnalysis.Core.Contratos;
using RefAnalysis.Core.Entidades;
using RefAnalysis.Core.Servicios;
using RefAnalysis.Infrastructure.Persistencia;
using System.Windows;
using System.Windows.Threading;

namespace RefAnalysis.App;

/// <summary>
/// Raíz de la aplicación: prepara la base de datos y compone las dependencias antes de mostrar la ventana.
/// </summary>
public partial class App : Application
{
    private ServiceProvider? _servicios;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Registramos los manejadores antes que nada, para que también cubran el arranque.
        DispatcherUnhandledException += AlErrorNoControlado;
        TaskScheduler.UnobservedTaskException += AlTareaNoObservada;

        try
        {
            // Migramos antes de crear la ventana, para que la interfaz nunca vea un esquema incompleto.
            var ruta = BaseDatosRefAnalysis.PrepararRutaPorDefecto();
            await BaseDatosRefAnalysis.MigrarAsync(ruta);

            _servicios = ConfigurarServicios(ruta);
            var ventana = _servicios.GetRequiredService<MainWindow>();
            MainWindow = ventana;
            ventana.Show();
        }
        catch (Exception ex)
        {
            RegistroErrores.Registrar(ex);
            MessageBox.Show(
                $"No se pudo preparar la base de datos local.\n\n{ex.Message}",
                "Ref Analysis",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _servicios?.Dispose();
        base.OnExit(e);
    }

    /// <summary>
    /// Contenedor de dependencias, para abrir ventanas secundarias desde la interfaz.
    /// </summary>
    public IServiceProvider Servicios =>
        _servicios ?? throw new InvalidOperationException("La aplicación todavía no está inicializada.");

    private void AlErrorNoControlado(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        RegistroErrores.Registrar(e.Exception);
        MessageBox.Show(
            $"Se ha producido un error inesperado.\n\n{e.Exception.Message}\n\n" +
            $"El detalle se ha guardado en:\n{RegistroErrores.RutaFichero}",
            "Ref Analysis",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        // Evitamos el cierre para poder seguir trabajando; el registro conserva el detalle.
        e.Handled = true;
    }

    private static void AlTareaNoObservada(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        RegistroErrores.Registrar(e.Exception);
        e.SetObserved();
    }

    private static ServiceProvider ConfigurarServicios(string ruta)
    {
        var servicios = new ServiceCollection();

        servicios.AddDbContextFactory<RefAnalysisDbContext>(opciones =>
            opciones.UseSqlite($"Data Source={ruta}"));

        servicios.AddSingleton(typeof(IRepositorioCatalogo<>), typeof(RepositorioCatalogo<>));
        servicios.AddSingleton(typeof(ServicioCatalogo<>));

        RegistrarCatalogo(servicios, "Equipos", nombre => new Equipo(nombre));
        RegistrarCatalogo(servicios, "Categorías", nombre => new Categoria(nombre));
        RegistrarCatalogo(servicios, "Competiciones", nombre => new Competicion(nombre));
        RegistrarCatalogo(servicios, "Federaciones", nombre => new Federacion(nombre));

        servicios.AddSingleton<MainWindowViewModel>();
        servicios.AddSingleton<MainWindow>();

        servicios.AddSingleton<IRepositorioAtributos, RepositorioAtributos>();
        servicios.AddSingleton<ServicioAtributos>();
        servicios.AddTransient<AtributosViewModel>();
        servicios.AddTransient<AtributosWindow>();

        return servicios.BuildServiceProvider();
    }

    private static void RegistrarCatalogo<T>(IServiceCollection servicios, string clave, Func<string, T> crear)
        where T : ElementoCatalogo =>
        servicios.AddSingleton<IAdministradorCatalogo>(p => new AdministradorCatalogo<T>(
            p.GetRequiredService<ServicioCatalogo<T>>(), clave, crear));
}