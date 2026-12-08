namespace RefAnalysis.Core.Servicios;

/// <summary>
/// Operación sobre un atributo que las reglas no permiten, como añadir opciones a un atributo de texto.
/// </summary>
public sealed class OperacionAtributoNoPermitidaException(string mensaje) : Exception(mensaje)
{
}