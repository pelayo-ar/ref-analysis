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
- Estado: pendiente.
- Pregunta: ¿un clip es siempre un archivo independiente o puede ser un intervalo de un vídeo largo?
- Impacto: modelo de datos, reproductor, exportación y colecciones.

### ADR-010 — Formato de intercambio
- Estado: pendiente.
- Alternativas: paquete ZIP `.refanalysis`, sidecar JSON o ambos.
- Impacto: experiencia de importación/exportación y compatibilidad.

### ADR-011 — Ubicación de datos
- Estado: pendiente.
- Alternativas: `%LOCALAPPDATA%` o `%APPDATA%`.
- Impacto: roaming, copias de seguridad y perfiles Windows.

### ADR-012 — Asociación manual con huella diferente
- Estado: pendiente.
- Pregunta: ¿permitir al usuario asociar un análisis a un vídeo cuya huella no coincide, registrando que fue una decisión manual?
- Impacto: seguridad de integridad y flexibilidad ante transcodificaciones.

### ADR-013 — Plantillas personales
- Estado: parcialmente acordada.
- Decisión: habrá plantillas comunes y posibilidad de que el observador cree propias.
- Pendiente: decidir si las personales se exportan/importan.

### ADR-014 — Entidad Action separada
- Estado: pendiente.
- Pregunta: ¿cada archivo contiene una acción o un partido/vídeo puede contener múltiples acciones?
- Impacto: estructura del dominio y consultas.
