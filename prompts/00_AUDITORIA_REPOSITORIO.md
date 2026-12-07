# Prompt 00 — Auditoría inicial del repositorio

Actúa como arquitecto y desarrollador senior especializado en C#, WPF, .NET y aplicaciones de escritorio.

Antes de escribir o modificar código:

1. Lee `CLAUDE.md` y todos los documentos de `documentation/`.
2. Inspecciona el repositorio real completo: solución, proyectos, referencias, configuración, código, pruebas y Git.
3. Comprueba qué coincide con la documentación y qué no.
4. Ejecuta, si el entorno lo permite, `dotnet build RefAnalysis.sln` y `dotnet test RefAnalysis.sln`. Informa de los resultados reales.
5. No modifiques archivos, no instales paquetes y no hagas commits.

Entrega un informe con:
- Estructura real.
- Tecnologías y versiones detectadas.
- Estado de compilación y pruebas.
- Dependencias y referencias entre proyectos.
- Problemas encontrados.
- Diferencias respecto a la documentación.
- Decisiones funcionales aún pendientes que bloquean el diseño.
- Recomendación del siguiente paso pequeño.

No inventes archivos, clases, resultados ni funcionalidades. Si algo no se puede comprobar, indícalo expresamente.
