# Plan de desarrollo por fases

## Fase 0 — Entorno y solución base
**Estado: completada según las comprobaciones del usuario.**

- Visual Studio Community 2026 y SDK .NET 10 configurados.
- Solución WPF y bibliotecas creadas.
- Referencias entre proyectos configuradas.
- `.gitignore` y `global.json` creados.
- Compilación correcta.
- Prueba xUnit inicial correcta.
- Repositorio GitHub sincronizado.

Criterio de salida: solución base compilable y repositorio sincronizado.

## Fase 1 — Especificación y arquitectura
- Revisar requisitos y preguntas abiertas.
- Confirmar si los vídeos representan archivos o intervalos.
- Aprobar modelo de dominio y relaciones.
- Acordar ubicación de datos y estrategia de backup.
- Definir primera versión mínima viable.
- Documentar decisiones (ADR).

Criterio de salida: decisiones estructurales aprobadas antes de crear el esquema definitivo.

## Fase 2 — Dominio y persistencia
- Entidades mínimas.
- DbContext y configuraciones.
- Migración inicial.
- Inicialización segura de base de datos.
- Servicios de acceso.
- Pruebas de dominio y persistencia.

Criterio de salida: base de datos creada y consultable; pruebas para relaciones y reglas críticas.

## Fase 3 — Catálogos y administración
- Árbol dinámico de etiquetas.
- Tipos de atributos y opciones.
- Equipos, categorías, competiciones, federaciones y árbitros.
- Plantillas.
- Interfaz administrativa.

Criterio de salida: el usuario puede modificar catálogos sin recompilar y los cambios persisten.

## Fase 4 — Reproductor y clasificación
- Integración LibVLCSharp.
- Abrir archivo/carpeta.
- Cola y navegación.
- Reproducción y controles.
- Asignación de etiquetas y atributos.
- Estados y guardado pendiente/lote.
- Gestión de errores y archivos desaparecidos.

Criterio de salida: flujo completo de análisis local de varios clips.

## Fase 5 — Plantillas y renombrado
- Constructor/previsualizador de plantillas.
- Lista blanca de marcadores.
- Saneado de nombres.
- Resolución de colisiones.
- Historial y reversión.
- Pruebas de errores del sistema de archivos.

Criterio de salida: renombrado seguro sin pérdida de referencia al original.

## Fase 6 — Importación y exportación
- Definir y versionar formato.
- Calcular SHA-256.
- Exportar configuración y análisis.
- Importar con validación y vista previa.
- Resolver conflictos.
- Pruebas de paquetes corruptos y versiones incompatibles.

Criterio de salida: dos instalaciones pueden intercambiar análisis y asociarlos al vídeo correcto.

## Fase 7 — Búsqueda, estadísticas y colecciones
- Búsqueda y filtros.
- Estadísticas prioritarias.
- Exportación CSV/Excel.
- Colecciones y comentarios.

Criterio de salida: el usuario puede recuperar y preparar acciones analizadas.

## Fase 8 — Calidad y distribución
- Pruebas funcionales y de instalación.
- Publicación autocontenida.
- Inno Setup.
- Icono y recursos definitivos (cuando el usuario los aporte).
- Pruebas de actualización y conservación de datos.
- Guía breve para observadores.

Criterio de salida: instalador probado en un equipo Windows 11 limpio.

## Forma de trabajar cada tarea

1. Definir objetivo y criterios de aceptación.
2. Inspeccionar código relacionado.
3. Proponer plan y archivos afectados.
4. Esperar aprobación si el cambio altera arquitectura o alcance.
5. Implementar en incrementos pequeños.
6. Añadir pruebas.
7. Ejecutar `dotnet build RefAnalysis.sln` y `dotnet test RefAnalysis.sln` cuando proceda.
8. Actualizar documentación.
9. Resumir resultados y dejar Git bajo control del usuario.
