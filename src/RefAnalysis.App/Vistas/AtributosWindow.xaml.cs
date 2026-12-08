using System.Windows;
using RefAnalysis.App.ViewModels;

namespace RefAnalysis.App.Vistas;

/// <summary>
/// Ventana de administración de atributos. Solo enlaza su modelo de vista y carga los datos al mostrarse.
/// </summary>
public partial class AtributosWindow : Window
{
    public AtributosWindow(AtributosViewModel modelo)
    {
        InitializeComponent();
        DataContext = modelo;
        Loaded += async (_, _) => await modelo.RecargarAsync();
    }
}