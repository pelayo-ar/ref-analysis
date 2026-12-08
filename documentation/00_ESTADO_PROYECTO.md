# Estado del proyecto

**Proyecto:** Ref Analysis
**Versión documental:** 0.3
**Estado:** 3.1 (catálogos) completada. Siguiente: 3.2 (árbol de etiquetas), pendiente de decisiones.

## Entorno

- Windows 11 x64, Visual Studio Community 2026, .NET SDK 10.0.401.
- Core, Infrastructure y Tests en net10.0. App en net10.0-windows.
- Paquetes: Microsoft.EntityFrameworkCore.Sqlite, Microsoft.EntityFrameworkCore.Design (solo App), CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection, xUnit.
- Repositorio: https://github.com/pelayo-ar/ref-analysis. Carpeta local: AnalisisArbitral.

## Verificación

- Fase 0: verificada.
- Incremento 1 (dominio): verificado.
- Incremento 2 (persistencia EF Core + SQLite): verificado. Migración InicialSchema aplicada.
- 3.1 (catálogos): compila sin errores y pasan 48 de 48 pruebas. Pruebas manuales de interfaz: pendientes de confirmar.

## Solución (estado real)

**RefAnalysis.Core**
- Entidades: ElementoCatalogo (base), Equipo, Categoria, Competicion, Federacion, Arbitro (apellidos, federación y categoría opcionales), Partido, Clip.
- Estados: EstadoClasificacion, EstadoHuella.
- Contratos: IRepositorioCatalogo<T>.
- Servicios: ServicioCatalogo<T> (nombres únicos, desactivación lógica), NombreDuplicadoException.

**RefAnalysis.Infrastructure**
- Persistencia: RefAnalysisDbContext, RefAnalysisDbContextFactory, BaseDatosRefAnalysis (ruta en %LOCALAPPDATA%\RefAnalysis, migración idempotente), CatalogoConfiguracion<T> (NOCASE e índice único sobre Nombre), CatalogosConfiguracion (configuración concreta de los cinco catálogos), ClipConfiguracion, PartidoConfiguracion, RepositorioCatalogo<T>.
- Migraciones: InicialSchema, IndicesNombreCatalogo.

**RefAnalysis.App**
- App.xaml.cs: raíz de composición. Migra la base antes de mostrar la ventana.
- MainWindow: menú Administración > Catálogos (Equipos, Categorías, Competiciones, Federaciones). Árbitros sin interfaz.
- ViewModels/MainWindowViewModel, Administracion/AdministradorCatalogo<T> e IAdministradorCatalogo.

**RefAnalysis.Tests**
- Dominio: ClipTests, PartidoTests, CatalogoTests.
- Persistencia: PersistenciaTests, ModeloTests, RepositorioCatalogoTests, InicializacionTests, BaseDatosTemporal, FabricaContextoTemporal.
- Servicios: ServicioCatalogoTests, RepositorioEnMemoria.

## Decisiones

**Aprobadas**
- ADR-001 a ADR-005, ADR-006 (catálogos configurables), ADR-007 (instalación autocontenida).
- ADR-009: un archivo = un clip = una acción.
- ADR-011: datos en %LOCALAPPDATA%\RefAnalysis.
- ADR-014: no hay entidad Action.
- ADR-015 (parcial): los árbitros se asignan al partido, no a la acción. Pendiente: qué son los «cambios de árbitro opcionales».
- ADR-016: ningún campo de partido es obligatorio. Las etiquetas generan el nombre del fichero.
- ADR-017: clases de dominio en español.
- Nombres de catálogo únicos dentro de cada catálogo, también frente a elementos desactivados (criterio aprobado en 3.1).
- Collation NOCASE para esos nombres (aplicada en 3.1).

**Propuestas pendientes de aprobación formal**
- ADR-018: campos añadidos por el observador en las plantillas. Reglas: referencia por identificador estable, atributos nuevos sin migración, segmentos vacíos omitidos con su separador, saneado de caracteres no válidos en Windows, temporada asignada al partido e introducida a mano.

**Pendientes**
- ADR-010: formato de intercambio (.refanalysis, sidecar o ambos).
- ADR-012: asociación manual con huella distinta.
- ADR-013: plantillas personales en exportación.
- Decisiones de 3.2 (árbol de etiquetas).

## Pendiente de revisión

- Microsoft.EntityFrameworkCore.Design se copia en la carpeta de salida de App porque está referenciado directamente. Para la fase 8, junto con la publicación.
- Filtro de elementos desactivados en selectores de nuevos registros: se implementa con partidos y clips (fase 4).
- Interfaz de Árbitro: formulario con apellidos y selectores de federación y categoría.

## Próximo paso

1. Confirmar pruebas manuales de 3.1 y hacer el commit.
2. Aprobar o corregir las decisiones de 3.2.
3. Incremento 3.2: árbol de etiquetas editable.