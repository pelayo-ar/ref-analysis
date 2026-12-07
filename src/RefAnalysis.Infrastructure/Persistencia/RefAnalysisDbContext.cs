using Microsoft.EntityFrameworkCore;
using RefAnalysis.Core.Entidades;

namespace RefAnalysis.Infrastructure.Persistencia;

public class RefAnalysisDbContext : DbContext
{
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RefAnalysisDbContext).Assembly);
    }
}