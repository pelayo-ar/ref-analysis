# Arquitectura propuesta

## 1. Enfoque

Aplicación de escritorio WPF con separación por responsabilidades, MVVM y persistencia local SQLite. La arquitectura debe ser suficientemente modular para evolucionar sin introducir capas o patrones innecesarios.

## 2. Proyectos

### RefAnalysis.Core
Contiene el dominio y los contratos independientes de infraestructura:
- Entidades y objetos de valor.
- Reglas de negocio.
- Enumeraciones únicamente para conceptos realmente cerrados y técnicos (por ejemplo, tipo de atributo soportado o estado de importación), nunca para el catálogo dinámico de etiquetas.
- Interfaces de repositorios y servicios cuando sean necesarias.
- Validaciones de dominio.

No debe depender de WPF, EF Core, SQLite ni LibVLCSharp.

### RefAnalysis.Infrastructure
Implementa:
- DbContext y configuraciones de EF Core.
- Repositorios/consultas.
- Migraciones de EF Core.
- Persistencia SQLite.
- Cálculo de huellas SHA-256 y operaciones de archivos.
- Serialización/importación/exportación.
- Integración con LibVLCSharp si se decide mantenerla fuera de App.

Depende de Core.

### RefAnalysis.App
Contiene:
- Aplicación WPF.
- Vistas XAML.
- ViewModels.
- Navegación y estado de interfaz.
- Composición de dependencias e inicio de la aplicación.
- Recursos, estilos y localización.
- Integración visual del reproductor.

Puede referenciar Core e Infrastructure para registrar las implementaciones en el contenedor DI. No debe colocar reglas de negocio complejas en code-behind.

### RefAnalysis.Tests
Pruebas unitarias y de integración. Separar pruebas de dominio de pruebas que necesiten SQLite o sistema de archivos.

## 3. Dirección de dependencias

```text
RefAnalysis.App ───────────────> RefAnalysis.Core
       │
       └───────────────────────> RefAnalysis.Infrastructure
                                      │
                                      └────> RefAnalysis.Core

RefAnalysis.Tests ─────────────> proyectos que pruebe
```

Core no conoce las implementaciones concretas. App actúa como raíz de composición y conecta interfaces con implementaciones.

No introducir proyectos adicionales (por ejemplo, Shared, Contracts, Services o Common) sin una necesidad demostrada.

## 4. MVVM

- Las vistas XAML presentan información y enlazan propiedades/comandos.
- Los ViewModels exponen estado y comandos para la interfaz.
- Los servicios de aplicación coordinan operaciones.
- El dominio conserva reglas que no deben depender de la interfaz.
- El code-behind se limita a comportamientos específicos de vista que no encajen razonablemente en binding/commands, especialmente integración con controles multimedia.

Usar CommunityToolkit.Mvvm cuando aporte valor. Evitar crear ViewModels gigantes o trasladar toda la lógica a ellos.

## 5. Inyección de dependencias

Registrar servicios y repositorios en un único punto de composición al iniciar la aplicación. Mantener el ciclo de vida de DbContext apropiado para una aplicación de escritorio: no compartir indefinidamente una instancia de contexto entre toda la aplicación. Diseñar unidades de trabajo/operaciones cortas y evitar contextos concurrentes.

## 6. Persistencia

- SQLite como base de datos local.
- EF Core para mapeo, consultas y migraciones.
- Aplicar restricciones, índices y relaciones explícitas.
- No almacenar vídeos dentro de SQLite.
- Guardar rutas y metadatos de archivo; la gestión de vídeos se mantiene en el sistema de archivos.
- Separar ubicación de base de datos y datos del usuario del directorio de instalación.
- Definir estrategia de migraciones y copias de seguridad antes de distribuir versiones.

## 7. Reproductor

Tecnología acordada: LibVLCSharp WPF y VideoLAN.LibVLC.Windows.

Antes de implementar el reproductor:
- Verificar compatibilidad de las versiones seleccionadas con el runtime y arquitectura de publicación.
- Probar formatos habituales y archivos problemáticos.
- Comprobar reproducción, pausa, búsqueda temporal, volumen, cámara lenta y avance fotograma a fotograma.
- Confirmar qué operaciones de fotograma soporta de forma fiable la biblioteca y qué limitaciones tiene.
- Liberar correctamente recursos multimedia al cambiar de vídeo o cerrar la aplicación.
- No bloquear el hilo de interfaz al abrir o analizar vídeos.

No prometer precisión de frame stepping sin validación práctica con los formatos y tasas de fotogramas objetivo.

## 8. Operaciones asíncronas

Operaciones potencialmente largas:
- Enumerar carpetas extensas.
- Calcular SHA-256 de archivos grandes.
- Importar/exportar paquetes.
- Consultar estadísticas amplias.
- Copiar/mover vídeos.

Deben ejecutarse de forma asíncrona con progreso y cancelación cuando sea razonable. La interfaz debe poder seguir respondiendo. No paralelizar operaciones de EF Core sobre la misma instancia de DbContext.

## 9. Archivos y renombrado

La base de datos y el sistema de archivos no comparten una transacción ACID. El renombrado debe diseñarse como operación coordinada:
1. Validar plantilla y datos.
2. Calcular el nombre candidato.
3. Resolver colisiones.
4. Comprobar origen y destino.
5. Ejecutar el movimiento/renombrado.
6. Actualizar persistencia e historial.
7. Si falla la persistencia, intentar restaurar el archivo y registrar claramente cualquier error de compensación.

Diseñar recuperación ante cierres inesperados y no ocultar inconsistencias.

## 10. Distribución

- Publicación autocontenida para Windows x64 inicialmente, salvo que el usuario solicite otra arquitectura.
- Inno Setup para crear instalador.
- Instalar binarios en la carpeta de aplicación.
- Guardar base de datos, configuración y datos del usuario en una ubicación de datos de aplicación adecuada, por ejemplo `%LOCALAPPDATA%` o `%APPDATA%`, decisión pendiente según si se desea configuración roaming.
- Las actualizaciones no deben sobrescribir la base de datos.
- Probar instalación limpia, actualización, desinstalación y conservación de datos.

## 11. Decisiones que requieren validación

- Ubicación exacta de los datos (LocalAppData frente a Roaming).
- Estrategia de backups y restauración.
- Organización de servicios de aplicación y repositorios.
- Alcance de integración de LibVLCSharp dentro de App o Infrastructure.
- Arquitectura x64 exclusiva o soporte adicional.
- Estrategia final de paquetes de intercambio.
