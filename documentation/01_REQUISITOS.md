# Requisitos funcionales y no funcionales

## 1. Objetivo

Aplicación local de escritorio para analizar vídeos de partidos de balonmano. Un observador reproduce clips, registra acciones y decisiones arbitrales, clasifica con etiquetas y metadatos, y puede compartir el análisis con otros observadores.

## 2. Usuarios y contexto

- Una instalación está destinada inicialmente a un único usuario local.
- Los vídeos se encuentran en el equipo o en unidades accesibles desde él.
- Los usuarios finales pueden no tener conocimientos técnicos.
- La interfaz y los mensajes deben estar en español.
- La aplicación debe funcionar sin depender de un servidor web ni de servicios externos para las funciones esenciales.

No se ha solicitado un sistema multiusuario, sincronización en la nube ni edición simultánea.

## 3. Gestión y reproducción de vídeos

### Requisitos
1. Abrir un vídeo individual mediante el explorador de archivos.
2. Seleccionar una carpeta y recorrer los vídeos que contiene.
3. Mostrar una cola de vídeos y navegar al anterior/siguiente sin cerrar el reproductor.
4. Mostrar el vídeo seleccionado y sus datos de análisis.
5. Permitir dejar un vídeo pendiente y continuar con el siguiente.
6. Permitir guardar una clasificación individual o guardar los cambios pendientes en lote.
7. Facilitar cámara lenta y avance/retroceso fotograma a fotograma, dentro de las capacidades reales del motor multimedia.

### Estados mínimos de clasificación
- **Sin clasificar:** aún no se ha completado la valoración.
- **Clasificado:** el observador considera que la clasificación está completada.
- **Dudoso:** existe incertidumbre o se requiere revisión.

No confundir estado de procesamiento con valoración de una decisión. Son conceptos relacionados, pero distintos: un clip puede estar clasificado y tener una valoración «dudosa».

## 4. Etiquetas y jerarquía configurable

- Un clip puede tener varias etiquetas simultáneas.
- Las etiquetas se organizan en una jerarquía editable.
- Ejemplos iniciales, no catálogo cerrado:
  - Técnico: golpe franco, falta en ataque, 7 metros.
  - Disciplinario: amonestación, exclusión, descalificación, informe, progresividad.
  - Anotador-cronometrador.
- El usuario administrador puede crear, renombrar, reordenar, mover y desactivar elementos desde la aplicación.
- No utilizar `enum` para el catálogo de acciones/etiquetas.
- Los identificadores internos de elementos configurables deben ser estables.

Debe decidirse cómo tratar la eliminación de una etiqueta ya utilizada. Propuesta: desactivación lógica por defecto; no borrar registros históricos ni romper análisis previos.

## 5. Atributos personalizados

El sistema debe permitir definir atributos y asignarles un tipo:
- Texto libre.
- Número.
- Fecha.
- Lista desplegable (selección única).
- Selección múltiple.
- Booleano.
- Valoración/decisión: correcta, incorrecta o dudosa.

Debe poderse definir un conjunto de opciones para los tipos de selección. La posibilidad de permitir valores personalizados adicionales debe configurarse por atributo.

Cada definición debe incluir, al menos, nombre, tipo, descripción opcional, obligatoriedad, estado activo y orden de presentación. Debe definirse si el atributo se aplica a clips, partidos, árbitros u otra entidad; no asumir que todos se aplican al clip.

## 6. Catálogos de referencia

Gestionar desde la aplicación:
- Equipos.
- Categorías.
- Competiciones.
- Federaciones territoriales.
- Árbitros.

Datos de árbitros:
- Nombre y apellidos.
- Federación territorial.
- Categoría o nivel arbitral.

Conviene permitir que un árbitro tenga más de una categoría o acreditación a lo largo del tiempo, pero el alcance exacto y el historial de cambios quedan pendientes de diseño.

## 7. Metadatos de partido y de acción

Datos previstos:
- Equipo local.
- Equipo visitante.
- Categoría.
- Competición.
- Fecha del partido.
- Jornada o ronda eliminatoria.
- Árbitro 1.
- Árbitro 2.

Datos de acción:
- Minuto y segundo de la acción.
- Tipo de decisión.
- Valoración del analista.
- Comentarios y observaciones.

Ningún campo de partido es obligatorio. Los árbitros del partido se nombran solo si se conocen. La acción no registra qué árbitro decidió. Las etiquetas podrán generar el nombre del fichero (ver sección 8).

Debe estudiarse una entidad Partido independiente para evitar repetir datos comunes en cada clip. Un clip puede pertenecer a un partido; la acción concreta y su marca temporal pertenecen al clip. Si un vídeo contiene un partido completo con muchas acciones, el diseño deberá aclarar si cada acción se registra como un clip lógico o como un intervalo dentro del vídeo original.

## 8. Plantillas de nombres

- La aplicación debe permitir crear plantillas para renombrar vídeos.
- El administrador puede definir plantillas comunes.
- El observador puede crear plantillas propias.
- El usuario elige una plantilla al renombrar.
- La plantilla se compone de campos seleccionables, orden, separadores y texto fijo.
- Ejemplos orientativos:

```text
{ARBITRO1}_{ARBITRO2}_{LOCAL}_{VISITANTE}_{ETIQUETA}.mp4
{LOCAL}-{VISITANTE}_{CATEGORIA}_{JORNADA}_{MINUTO}-{SEGUNDO}.mp4
```

La sintaxis definitiva debe usar una lista blanca de marcadores admitidos. Nunca evaluar código arbitrario ni expresiones ejecutables.

### Colisiones y reversión
- Si existe el nombre de destino, añadir `_2`, `_3`, etc. antes de la extensión hasta encontrar un nombre libre.
- Conservar el nombre y la ruta originales.
- Mantener historial de renombrados.
- Permitir revertir el último renombrado cuando el archivo de origen/destino siga disponible y no exista conflicto.

## 9. Importación, exportación e intercambio

Separar conceptualmente:

### Configuración
Incluye jerarquías de etiquetas, definiciones de atributos, opciones, catálogos y plantillas. Debe conservar identificadores estables y disponer de versión de esquema.

### Análisis
Incluye metadatos de partido, clips, etiquetas asignadas, valores de atributos, valoraciones, comentarios y otros datos del análisis.

### Asociación del análisis con el vídeo
No utilizar el nombre del archivo como identificador. Propuesta técnica:
- UUID interno del clip.
- Huella SHA-256 del contenido del vídeo.
- Manifiesto exportable versionado.

Se propone estudiar un paquete portable `.refanalysis` (ZIP con manifiesto y metadatos; incluir vídeo opcionalmente solo si el usuario lo decide) y/o un archivo sidecar. La elección final está pendiente.

Al importar:
- Si el vídeo coincide exactamente con la huella, asociar el análisis.
- Si no coincide, no asignar el análisis automáticamente.
- Si el vídeo fue transcodificado o editado, la huella puede cambiar; pedir intervención manual o volver a clasificar.
- Nunca inferir etiquetas o metadatos a partir del nombre del vídeo.
- Si solo se recibe el vídeo y no sus metadatos, el observador debe clasificarlo de nuevo.

La importación de configuración debe contemplar versiones, elementos ya existentes, conflictos y duplicados. No sobrescribir silenciosamente configuraciones existentes.

## 10. Búsqueda, estadísticas y formación

Funcionalidades deseadas:
- Buscar clips por etiquetas.
- Filtrar por equipos, árbitros, competición y fecha.
- Filtrar por valoración y estado.
- Consultar estadísticas.
- Exportar listados a CSV o Excel.
- Crear colecciones de clips para sesiones de formación.
- Añadir comentarios a clips.

El alcance exacto de estadísticas y formato de colecciones debe definirse antes de implementar esas pantallas.

## 11. Administración

- Panel de administración accesible desde el menú.
- No se requiere inicialmente autenticación, roles ni contraseña de administrador.
- Desde el panel se gestionan etiquetas, atributos, catálogos y plantillas.
- Los cambios de configuración no deben requerir recompilar la aplicación.

## 12. Requisitos no funcionales

- Windows 11 como objetivo inicial.
- Instalador `.exe` con accesos directos.
- Publicación autocontenida para que el observador no tenga que instalar .NET.
- Los datos del usuario deben sobrevivir a actualizaciones y desinstalaciones normales, salvo elección expresa de borrado.
- Interfaz clara, moderna, coherente y completamente en español.
- La interfaz no debe bloquearse al calcular huellas de vídeos grandes ni al realizar operaciones largas.
- Gestión robusta de errores de archivo, permisos, disco lleno, vídeos no compatibles y cierres inesperados.
- Copias de seguridad y migraciones de base de datos.
- Código modular y pruebas automatizadas para lógica crítica.

## 13. Cuestiones pendientes de confirmar

1. ¿Un registro de clip representa siempre un archivo de vídeo independiente o también puede representar un intervalo dentro de un vídeo largo?
2. ¿Se guardará un único partido por vídeo o varios partidos/segmentos?
3. ¿Las plantillas personales deben incluirse en exportaciones de configuración o ser estrictamente locales?
4. ¿Qué formato final se prefiere para intercambiar análisis: paquete `.refanalysis`, sidecar JSON, o ambos?
5. ¿Se permite importar metadatos aunque la huella no coincida, pero solicitando confirmación manual?
6. ¿Qué campos de partido son obligatorios?
7. ¿Qué estadísticas son prioritarias para la primera versión?
8. ¿Se necesita un historial de árbitros y sus categorías por temporada?
9. ¿Qué formatos de vídeo deben probarse como mínimo?
10. ¿Cómo se gestionan vídeos movidos entre carpetas o discos externos?

Estas preguntas no deben bloquear la creación del esqueleto técnico, pero sí deben resolverse antes de cerrar el diseño de datos y el flujo de intercambio.
