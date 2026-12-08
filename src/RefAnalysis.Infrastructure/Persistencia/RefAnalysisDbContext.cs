using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public class RefAnalysisDbContext : DbContext
{
    /// <summary>
    /// Nombre de la propiedad de sombra donde guardamos la clave comparable de cada nombre.
    /// </summary>
    public const string PropiedadClaveNombre = "ClaveNombre";

    public RefAnalysisDbContext(DbContextOptions<RefAnalysisDbContext> opciones)
        : base(opciones)
    {
    }

    public DbSet<Clip> Clips => Set<Clip>();

    public DbSet<Partido> Partidos => Set<Partido>();

    public DbSet<Equipo> Equipos => Set<Equipo>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    public DbSet<Competicion> Competiciones => Set<Competicion>();

    public DbSet<Federacion> Federaciones => Set<Federacion>();

    public DbSet<Arbitro> Arbitros => Set<Arbitro>();

    public override int SaveChanges()
    {
        AplicarClavesNombre();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AplicarClavesNombre();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Rellena la clave de las filas anteriores a esa columna. Si no hay filas pendientes, no cambia nada.
    /// </summary>
    public async Task CompletarClavesNombreAsync(CancellationToken cancellationToken = default)
    {
        await CargarSinClaveAsync<Equipo>(cancellationToken);
        await CargarSinClaveAsync<Categoria>(cancellationToken);
        await CargarSinClaveAsync<Competicion>(cancellationToken);
        await CargarSinClaveAsync<Federacion>(cancellationToken);
        await CargarSinClaveAsync<Arbitro>(cancellationToken);
        await CargarSinClaveAsync<NodoEtiqueta>(cancellationToken);

        await SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RefAnalysisDbContext).Assembly);
    }

    private void AplicarClavesNombre()
    {
        // Calculamos la clave de todo elemento de catálogo que se vaya a guardar, sea nuevo o modificado.
        foreach (var entrada in ChangeTracker.Entries())
        {
            if (entrada.Entity is ElementoCatalogo elemento
                && entrada.State is not (EntityState.Deleted or EntityState.Detached))
            {
                entrada.Property(PropiedadClaveNombre).CurrentValue = ClaveNombre.De(elemento.Nombre);
            }
        }
    }

    private async Task CargarSinClaveAsync<T>(CancellationToken cancellationToken) where T : ElementoCatalogo =>
        await Set<T>()
            .Where(e => EF.Property<string?>(e, PropiedadClaveNombre) == null)
            .ToListAsync(cancellationToken);
}