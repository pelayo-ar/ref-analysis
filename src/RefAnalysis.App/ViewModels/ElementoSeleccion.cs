namespace RefAnalysis.App.ViewModels;

/// <summary>
/// Par valor y etiqueta para las listas desplegables.
/// </summary>
public sealed record ElementoSeleccion<T>(T Valor, string Etiqueta);