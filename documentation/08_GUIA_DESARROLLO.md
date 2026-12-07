# Guía de desarrollo local

## Requisitos del entorno ya verificados

- Visual Studio Community 2026.
- SDK .NET 10.0.401.
- Git.
- Plantilla WPF disponible.
- Windows Desktop runtime/targeting pack instalado.

No instalar dependencias globales innecesarias. Los paquetes NuGet se añadirán al proyecto concreto cuando una tarea los necesite.

## Comandos habituales

Desde la raíz del repositorio:

```powershell
dotnet build RefAnalysis.sln
dotnet test RefAnalysis.sln
```

Consultar SDKs:

```powershell
dotnet --list-sdks
dotnet --info
```

Consultar estado Git:

```powershell
git status -sb
git log -5 --oneline
```

## Convenciones recomendadas

- Una responsabilidad clara por clase.
- Métodos pequeños con nombres expresivos.
- Evitar lógica de negocio en code-behind.
- Evitar consultas EF Core dispersas por los ViewModels.
- Usar async/await para operaciones de E/S.
- No usar `.Result` o `.Wait()` en el hilo de interfaz.
- No compartir un DbContext entre operaciones concurrentes.
- Capturar excepciones en los límites adecuados y mostrar mensajes comprensibles.
- No ignorar errores de archivos o persistencia.

## Pruebas

Probar especialmente:
- Reglas de clasificación.
- Asignación múltiple de etiquetas.
- Validación de atributos.
- Generación de nombres.
- Colisiones de nombres.
- Reversión de renombrado.
- Huellas SHA-256.
- Importación de paquetes válidos, corruptos y de versiones no compatibles.
- Persistencia y migraciones.

## Git

El usuario controla commits y pushes. Claude debe sugerir mensajes claros, por ejemplo:
- `feat: add configurable tag catalogue`
- `feat: implement clip classification workflow`
- `test: cover rename collision handling`
- `docs: update data exchange specification`

No hacer commit/push sin petición explícita.
