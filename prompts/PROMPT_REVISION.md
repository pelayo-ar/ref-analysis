# Prompt de revisión — Ref Analysis

Revisa el parche adjunto junto con el contexto actualizado. No modifiques nada todavía.

Comprueba:
- Coherencia con CLAUDE.md y documentación.
- Compatibilidad con arquitectura y tecnologías aprobadas.
- Errores potenciales de compilación C#, XAML y WPF.
- Nulabilidad, async/await, ciclo de vida y liberación de recursos.
- Persistencia, EF Core y SQLite.
- Seguridad y robustez de operaciones de archivos.
- Casos límite y pruebas ausentes.
- Documentación desactualizada.
- Dependencias nuevas y su justificación.

Distingue problemas confirmados de sospechas. Cita archivo y zona concreta. No afirmes haber ejecutado compilación ni pruebas. Devuelve una revisión priorizada: bloqueantes, importantes y menores. Recomienda si conviene aplicar el parche.
