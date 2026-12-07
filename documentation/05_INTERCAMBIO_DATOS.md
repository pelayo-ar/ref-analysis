# Intercambio de configuración y análisis

## 1. Objetivo

Permitir que distintos observadores intercambien vídeos y sus análisis sin depender del nombre del archivo ni de una conexión entre instalaciones.

## 2. Separar dos tipos de exportación

### Paquete de configuración
Puede contener:
- Jerarquía de etiquetas.
- Definiciones de atributos.
- Opciones de atributos.
- Catálogos de equipos, categorías, competiciones, federaciones y árbitros.
- Plantillas comunes.
- Versión del formato.
- Identificadores estables.

No debe incluir rutas locales ni información privada del equipo del usuario.

### Paquete de análisis
Puede contener:
- Metadatos del partido.
- Identidad del clip.
- Huella del vídeo.
- Etiquetas asignadas.
- Valores de atributos.
- Valoración.
- Comentarios.
- Historial relevante si el usuario lo desea.
- Referencias a elementos de configuración por ID estable.

## 3. Formato candidato

Estudiar un archivo `.refanalysis` como contenedor ZIP con:
- `manifest.json`: versión, tipo de paquete, UUIDs y metadatos generales.
- `analysis.json`: análisis exportado.
- `configuration.json` opcional: elementos de configuración necesarios para interpretar el análisis.
- `checksums.json` opcional: integridad de los archivos internos.
- `videos/` opcional, solo si el usuario decide incluir los vídeos.

No asumir que incluirá siempre el vídeo. El usuario puede enviar el vídeo por otro canal y el paquete de análisis por separado.

JSON debe tener versión de esquema y validación estricta. No deserializar tipos arbitrarios ni permitir ejecución de contenido incluido.

## 4. Identificación del vídeo

Usar:
- `ClipId`: UUID de la entidad dentro del análisis.
- `ContentHashSha256`: huella SHA-256 del contenido exacto del archivo.
- Tamaño y duración como datos auxiliares, no como prueba de identidad.

No usar nombre, extensión o ruta como identificador fiable.

### Limitaciones
- Cambiar el nombre no cambia la huella.
- Mover el archivo no cambia la huella.
- Transcodificar, recortar, recomprimir o editar el vídeo normalmente cambia la huella.
- Dos copias idénticas tendrán la misma huella; el sistema debe decidir si representan el mismo contenido o registros distintos.

Calcular hashes en segundo plano, con progreso y cancelación. No recalcular innecesariamente si tamaño/fecha de modificación y política de caché permiten reutilizar una huella previamente verificada. La caché no debe convertirse en una falsa garantía de integridad si el archivo puede haber cambiado.

## 5. Importación segura

1. Validar extensión y estructura del paquete.
2. Validar versión de esquema.
3. Validar tamaños y rutas internas para evitar extracción fuera del destino (ZIP Slip).
4. Leer manifiesto y validar integridad.
5. Resolver referencias por ID estable.
6. Buscar el vídeo por huella.
7. Si coincide, proponer asociar el análisis.
8. Si no coincide, no asociar automáticamente.
9. Mostrar conflictos y permitir cancelar.
10. Guardar de forma consistente y dejar trazabilidad de la importación.

Si el usuario autoriza una asociación manual pese a que la huella no coincide, guardar explícitamente que fue una asociación manual y no una coincidencia verificada.

## 6. Importación de configuración

- Fusionar por identificadores estables.
- No duplicar elementos ya existentes con el mismo ID.
- No sobrescribir silenciosamente un elemento local modificado.
- Detectar conflictos cuando un mismo ID tiene contenidos diferentes.
- Permitir al usuario elegir o revisar la resolución.
- No borrar elementos locales que no estén en el paquete importado.
- Mantener compatibilidad con versiones anteriores cuando sea viable.

## 7. Exportación

- Permitir elegir qué análisis se exportan.
- Permitir incluir o excluir el vídeo.
- Si no se incluye vídeo, informar claramente de que el destinatario necesitará el archivo original.
- No incluir rutas absolutas locales innecesarias.
- Evitar exportar información no seleccionada por el usuario.
- Generar paquetes atómicamente (archivo temporal y sustitución al completar).

## 8. Decisiones pendientes

- Adoptar `.refanalysis`, sidecar JSON o ambos.
- Si un paquete incluye configuración completa o solo los elementos referenciados.
- Cómo gestionar IDs que existen en ambos equipos con definiciones divergentes.
- Si se admite asociación manual de hash no coincidente.
- Si se incluyen vídeos dentro del paquete y límites de tamaño.
- Política de compresión, cifrado o contraseña (no solicitados inicialmente; no añadir sin aprobación).
