namespace RefAnalysis.Core.Servicios;

/// <summary>
/// Operación del árbol que no se permite, como mover un nodo dentro de su propio subárbol.
/// </summary>
public sealed class OperacionArbolNoPermitidaException(string mensaje) : Exception(mensaje)
{
}