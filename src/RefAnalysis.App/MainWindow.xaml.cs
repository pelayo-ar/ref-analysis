using System.Windows;
using RefAnalysis.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using RefAnalysis.App.Vistas;

namespace RefAnalysis.App;

/// <summary>
/// Ventana principal. Solo enlaza su modelo de vista; la lógica está en MainWindowViewModel.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel modelo)
    {
        InitializeComponent();
        DataContext = modelo;
    }

    private void AbrirAtributos_Click(object sender, RoutedEventArgs e)
    {
        var ventana = ((App)Application.Current).Servicios.GetRequiredService<AtributosWindow>();
        ventana.Owner = this;
        ventana.Show();
    }
}