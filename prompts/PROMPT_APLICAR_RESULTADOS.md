# Prompt para comunicar resultados de Windows — Ref Analysis

He aplicado el parche en mi Windows. Analiza estos resultados reales:

**Validación del parche**
```text
[pegar resultado de git apply --check]
```

**Compilación**
```text
[pegar resultado de dotnet build RefAnalysis.sln]
```

**Pruebas**
```text
[pegar resultado de dotnet test RefAnalysis.sln]
```

**Comportamiento observado**
[describir pasos, resultado esperado y resultado real]

No supongas que una prueba ha pasado si no aparece en la salida. Propón una corrección mínima y devuelve un nuevo parche unificado completo compatible con git apply. No hagas cambios no relacionados.
