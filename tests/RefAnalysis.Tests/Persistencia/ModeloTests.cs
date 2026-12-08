using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;
using Xunit;

namespace RefAnalysis.Tests.Persistencia;

public sealed class ModeloTests : IDisposable
{
    private readonly BaseDatosTemporal _baseDatos = new();

    public void Dispose() => _baseDatos.Dispose();

    [Theory]
    [InlineData(typeof(Equipo), "Equipos")]
    [InlineData(typeof(Categoria), "Categorias")]
    [InlineData(typeof(Competicion), "Competiciones")]
    [InlineData(typeof(Federacion), "Federaciones")]
    [InlineData(typeof(Arbitro), "Arbitros")]
    public void CadaCatalogoSeMapeaASuTablaConClavePrimaria(Type tipo, string tabla)
    {
        using var contexto = _baseDatos.CrearContexto();

        var entidad = contexto.Model.FindEntityType(tipo);

        Assert.NotNull(entidad);
        Assert.Equal(tabla, entidad.GetTableName());
        Assert.NotNull(entidad.FindPrimaryKey());
    }

    [Fact]
    public void NodoEtiquetaSeMapeaConPadreEIndicesDeHermanos()
    {
        using var contexto = _baseDatos.CrearContexto();

        var entidad = contexto.Model.FindEntityType(typeof(NodoEtiqueta));

        Assert.NotNull(entidad);
        Assert.Equal("NodosEtiqueta", entidad.GetTableName());
        Assert.Single(entidad.GetForeignKeys());
        Assert.Equal(2, entidad.GetIndexes().Count());
    }
}