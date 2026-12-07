using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Tests.Dominio;

public class CatalogoTests
{
    [Fact]
    public void Equipo_con_nombre_vacio_lanza_excepcion()
    {
        Assert.Throws<ArgumentException>(() => new Equipo("  "));
    }

    [Fact]
    public void Equipo_normaliza_el_nombre_y_empieza_activo()
    {
        var equipo = new Equipo("  BM Gijón  ");

        Assert.Equal("BM Gijón", equipo.Nombre);
        Assert.True(equipo.Activo);
        Assert.NotEqual(Guid.Empty, equipo.Id);
    }

    [Fact]
    public void Renombrar_con_nombre_vacio_conserva_el_nombre_anterior()
    {
        var categoria = new Categoria("Senior");

        Assert.Throws<ArgumentException>(() => categoria.Renombrar(""));
        Assert.Equal("Senior", categoria.Nombre);
    }

    [Fact]
    public void Desactivar_y_reactivar_no_cambia_el_identificador()
    {
        var competicion = new Competicion("Liga");
        var id = competicion.Id;

        competicion.Desactivar();
        Assert.False(competicion.Activo);

        competicion.Activar();
        Assert.True(competicion.Activo);
        Assert.Equal(id, competicion.Id);
    }

    [Fact]
    public void Arbitro_solo_con_nombre_deja_los_opcionales_vacios()
    {
        var arbitro = new Arbitro("Ana");

        Assert.Equal("Ana", arbitro.Nombre);
        Assert.Null(arbitro.Apellidos);
        Assert.Null(arbitro.FederacionId);
        Assert.Null(arbitro.CategoriaId);
    }

    [Fact]
    public void Arbitro_normaliza_apellidos_vacios_a_nulo()
    {
        var arbitro = new Arbitro("Ana", "   ");

        Assert.Null(arbitro.Apellidos);
    }

    [Fact]
    public void Arbitro_permite_asignar_federacion_y_categoria()
    {
        var federacion = Guid.NewGuid();
        var categoria = Guid.NewGuid();
        var arbitro = new Arbitro("Ana", "Pérez");

        arbitro.AsignarFederacion(federacion);
        arbitro.AsignarCategoria(categoria);

        Assert.Equal(federacion, arbitro.FederacionId);
        Assert.Equal(categoria, arbitro.CategoriaId);
    }
}
