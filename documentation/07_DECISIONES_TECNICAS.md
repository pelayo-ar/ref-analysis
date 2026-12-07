# Registro de decisiones técnicas

Este documento registra decisiones acordadas y propuestas pendientes. Actualizarlo cuando el usuario confirme una decisión.

## Decisiones acordadas

### ADR-001 — Aplicación de escritorio Windows
- Estado: aceptada.
- Decisión: WPF sobre .NET 10.
- Motivo: objetivo inicial Windows 11; integración nativa con escritorio y herramientas conocidas.

### ADR-002 — C#
- Estado: aceptada.
- Decisión: C# 14 y .NET 10 LTS.
- Motivo: entorno elegido y soporte a largo plazo.

### ADR-003 — Arquitectura MVVM
- Estado: aceptada.
- Decisión: WPF + MVVM.
- Motivo: separación entre interfaz y lógica de presentación, testabilidad y mantenimiento.

### ADR-004 — SQLite y EF Core
- Estado: aceptada.
- Decisión: base de datos SQLite con Entity Framework Core.
- Motivo: persistencia local sin servidor externo.

### ADR-005 — Motor multimedia
- Estado: aceptada como tecnología prevista; pendiente de validación técnica.
- Decisión: LibVLCSharp WPF y VideoLAN.LibVLC.Windows.
- Motivo: reproducción local de distintos formatos.

### ADR-006 — Catálogos configurables
- Estado: aceptada.
- Decisión: etiquetas, acciones, categorías y atributos deben almacenarse como datos configurables, no como enums rígidos.
- Motivo: administración sin recompilar.

### ADR-007 — Instalación autocontenida
- Estado: aceptada.
- Decisión: publicar la aplicación de forma autocontenida y crear instalador con Inno Setup.
- Motivo: facilitar uso por observadores no técnicos.

### ADR-008 — Identidad de archivos compartidos
- Estado: propuesta técnica preferida; falta aprobación del formato final.
- Decisión propuesta: UUID interno + SHA-256 para identificar el contenido exacto.
- Motivo: el nombre y la ruta pueden cambiar y no son identificadores fiables.

## Decisiones pendientes

### ADR-009 — Unidad de análisis
- Estado: aceptada para el MVP.
- Decisión: un archivo de vídeo equivale a un clip y a una acción. Los intervalos dentro de un vídeo largo quedan fuera del MVP.
- Impacto: modelo de datos, reproductor, exportación y colecciones.

### ADR-010 — Formato de intercambio
- Estado: pendiente.
- Alternativas: paquete ZIP `.refanalysis`, sidecar JSON o ambos.
- Impacto: experiencia de importación/exportación y compatibilidad.

### ADR-011 — Ubicación de datos
- Estado: aceptada.
- Decisión: `%LOCALAPPDATA%\RefAnalysis`.
- Motivo: una base SQLite no se sincroniza bien con el perfil móvil (roaming) de Windows.
- Impacto: copias de seguridad y perfiles Windows.

### ADR-012 — Asociación manual con huella diferente
- Estado: pendiente.
- Pregunta: ¿permitir al usuario asociar un análisis a un vídeo cuya huella no coincide, registrando que fue una decisión manual?
- Impacto: seguridad de integridad y flexibilidad ante transcodificaciones.

### ADR-013 — Plantillas personales
- Estado: parcialmente acordada.
- Decisión: habrá plantillas comunes y posibilidad de que el observador cree propias.
- Pendiente: decidir si las personales se exportan/importan.

### ADR-014 — Entidad Action separada
- Estado: aceptada para el MVP (no se crea entidad Action).
- Decisión: cada archivo contiene una sola acción; sus datos viven en el clip. Se revisará si un vídeo puede contener varias acciones.
- Impacto: estructura del dominio y consultas.

### ADR-015 — Árbitros en el partido, no en la acción
- Estado: aceptada.
- Decisión: los árbitros se nombran en el partido si se conocen. La acción no registra qué árbitro decidió.
- Pendiente: definir qué son los «cambios de árbitro opcionales».

### ADR-016 — Campos de partido opcionales
- Estado: aceptada.
- Decisión: ningún campo de partido es obligatorio. Las etiquetas generarán el nombre del fichero (fase de plantillas).

### ADR-017 — Nombres de dominio en español
- Estado: aceptada.
- Decisión: las clases de dominio usan nombres en español según `CLAUDE.md`. Este documento y `03_MODELO_DATOS.md` usan nombres en inglés como referencia conceptual.
