# Estado del proyecto

**Proyecto:** Ref Analysis
**Versión documental:** 0.2
**Estado:** Fase 2 completada. Incrementos 1 (dominio) y 2 (persistencia EF Core + SQLite) implementados y verificados en Windows. Siguiente: incremento 3 (catálogos y administración).

## Verificación

- Fase 0: compilación y prueba de plantilla correctas.
- Incremento 1 (dominio): compilación y pruebas de dominio correctas.
- Incremento 2 (persistencia): compilación, pruebas correctas, migración `InicialSchema` generada y aplicada a `%LOCALAPPDATA%\RefAnalysis\refanalysis.db`. Una segunda aplicación no realiza cambios.

## Pendiente de revisar

- Comprobar en la fase 8 que `Microsoft.EntityFrameworkCore.Design` no se incluye en la publicación.
- La aplicación todavía no migra la base de datos al arrancar. Se hará con la composición de dependencias de la primera pantalla.
- Eliminar `UnitTest1.cs` y `Core/Class1.cs` cuando haya pruebas suficientes.

## Entorno confirmado por el usuario

- Windows 11, x64.
- Visual Studio Community 2026, versión 18.10.3.
- .NET SDK 10.0.401.
- MSBuild 18.9.11.
- Runtime .NET 10.0.12.
- `Microsoft.WindowsDesktop.App 10.0.12` instalado.
- Plantilla WPF disponible (`dotnet new list wpf`).
- Git 2.49.0.windows.1.
- Proyecto dirigido a `net10.0` y aplicación WPF a `net10.0-windows`.

## Solución

Solución `RefAnalysis.sln` con:
- `src/RefAnalysis.App` (WPF). Sin cambios en este incremento.
- `src/RefAnalysis.Core` (biblioteca de clases). Dominio del incremento 1.
- `src/RefAnalysis.Infrastructure` (biblioteca de clases). Sin cambios: `Class1.cs` vacío.
- `tests/RefAnalysis.Tests` (xUnit). Pruebas del dominio en `Dominio/`.

Se conserva `UnitTest1.cs`, la prueba de plantilla, pendiente de eliminar cuando haya pruebas reales suficientes. Se conserva `Core/Class1.cs` por la misma razón.

## Decisiones confirmadas por el usuario

- Unidad de análisis MVP: un archivo = un clip = una acción (ADR-009, ADR-014).
- Árbitros: se nombran en el partido si se conocen; la acción no registra el árbitro que decide (ADR-015).
- Ningún campo de partido es obligatorio; las etiquetas generarán el nombre del fichero (ADR-016).
- Ubicación de datos: `%LOCALAPPDATA%\RefAnalysis` (ADR-011).
- Atributos dinámicos con tabla de valores y clave externa explícita hacia el clip.
- Nombres de dominio en español (ADR-017).
- Pendientes sin bloquear el esquema: formato de intercambio (ADR-010), asociación manual con huella distinta (ADR-012), plantillas personales en exportación (ADR-013).

## Incremento 1 de la fase 2 (dominio)

Implementado en `RefAnalysis.Core`, sin dependencias externas:
- Enumeraciones `EstadoClasificacion` (sin clasificar, clasificado, dudoso) y `EstadoHuella` (pendiente, calculando, calculado, error).
- Base `ElementoCatalogo`: identificador UUID, nombre validado y normalizado, activación y desactivación lógica.
- Catálogos `Equipo`, `Categoria`, `Competicion`, `Federacion` y `Arbitro` (con federación y categoría opcionales).
- `Partido` con `DatosPartido`: todos los campos opcionales; equipos y árbitros distintos cuando ambos están informados.
- `Clip`: identidad UUID, ruta y nombre originales, ruta y nombre actuales, huella SHA-256 validada, estados, partido opcional y fechas de creación y modificación. La fecha se recibe como parámetro para que las pruebas sean deterministas.

Pruebas en `tests/RefAnalysis.Tests/Dominio/`: `ClipTests`, `PartidoTests` y `CatalogoTests`.

**No incluido todavía:** EF Core, DbContext, migraciones, etiquetas, atributos, plantillas, reproductor e importación/exportación.

## Verificación

- Fase 0: compilación y prueba de plantilla correctas, según comunicó el usuario.
- Incremento 1: **no verificado**. El código se escribió en un entorno sin SDK de .NET y sin acceso a NuGet, así que no se ha compilado ni ejecutado. Pendiente:

```powershell
dotnet build RefAnalysis.sln
dotnet test RefAnalysis.sln
```

## GitHub

Repositorio: https://github.com/pelayo-ar/ref-analysis

HEAD remoto observado al preparar este incremento: `019e96a doc: promts y documentacion preparada para la IA`. El HEAD anterior anotado en la versión 0.1 de este documento (`ec99183`) no aparece en el clon superficial que se usó para la revisión.

Rama de trabajo propuesta para este incremento: `feature/dominio-core`.

## Próximo paso

1. Compilar y ejecutar pruebas en Windows. Si falla algo, se corrige antes de avanzar.
2. Aclarar qué son los «cambios de árbitro opcionales» (ADR-015).
3. Incremento 2 de la fase 2: EF Core con SQLite, DbContext, configuraciones, migración inicial e inicialización de la base de datos en `%LOCALAPPDATA%\RefAnalysis`. Requiere aprobar los paquetes `Microsoft.EntityFrameworkCore.Sqlite` y, si procede, la herramienta `dotnet-ef`.
