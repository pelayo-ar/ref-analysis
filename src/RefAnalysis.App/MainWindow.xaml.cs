using System.Windows;
using RefAnalysis.App.ViewModels;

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
}