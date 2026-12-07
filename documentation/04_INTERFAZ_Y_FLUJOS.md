# Interfaz y flujos de usuario

## 1. Criterios generales

- Aplicación completamente en español.
- Interfaz moderna, clara y consistente.
- Diseñada para observadores que no tienen por qué conocer conceptos técnicos.
- Priorizar que el vídeo permanezca visible mientras se revisan y registran datos.
- No sobrecargar la pantalla principal con funciones administrativas poco frecuentes.
- Accesibilidad básica: controles identificables, estados visibles y navegación coherente.

## 2. Ventana principal — propuesta

Distribución conceptual:
- Área principal de reproducción.
- Controles de reproducción y navegación temporal.
- Panel lateral o inferior de metadatos y clasificación.
- Cola/lista de vídeos para cambiar de elemento.
- Indicador visible del estado del clip.
- Acciones claras para guardar, dejar pendiente y pasar al siguiente.

La composición concreta debe prototiparse antes de implementar la vista final.

## 3. Apertura de vídeos

Flujos disponibles:
1. Abrir archivo individual.
2. Abrir carpeta y cargar vídeos compatibles.
3. Añadir archivos a una cola existente.
4. Seleccionar anterior/siguiente desde la cola.

Debe definirse cómo se ordena la carpeta, cómo se filtran extensiones y qué ocurre si un archivo desaparece o no puede abrirse.

## 4. Clasificación

- Mostrar árbol de etiquetas.
- Permitir asignar varias etiquetas.
- Diferenciar grupos de etiquetas de etiquetas seleccionables si el modelo lo requiere.
- Mostrar atributos dinámicos definidos por el administrador.
- Permitir guardar el clip actual o dejarlo pendiente.
- Ofrecer una acción de guardado por lotes para cambios pendientes.
- Indicar si hay cambios sin guardar antes de cambiar de vídeo o cerrar la aplicación.

## 5. Administración

Acceso desde el menú principal. Secciones previstas:
- Árbol de etiquetas.
- Definiciones de atributos y opciones.
- Equipos.
- Categorías.
- Competiciones.
- Federaciones.
- Árbitros.
- Plantillas de renombrado.

No requiere roles ni contraseña en la primera versión.

## 6. Renombrado

Flujo sugerido:
1. Elegir una plantilla.
2. Mostrar los valores que se usarán.
3. Previsualizar el nombre resultante.
4. Advertir de campos vacíos o valores no disponibles.
5. Resolver colisiones.
6. Confirmar.
7. Mostrar resultado y ofrecer revertir.

No renombrar silenciosamente en segundo plano sin que el observador pueda comprobar el resultado.

## 7. Importación y exportación

Separar claramente:
- Importar/exportar configuración.
- Importar/exportar análisis.
- Importar un paquete de vídeo y análisis, si se adopta el formato `.refanalysis`.

Antes de aplicar una importación, mostrar un resumen de lo que se añadirá, actualizará, omitirá o entra en conflicto.

## 8. Búsqueda y colecciones

Pantallas futuras:
- Búsqueda avanzada con filtros combinables.
- Estadísticas.
- Exportación CSV/Excel.
- Colecciones de formación.

Estas pantallas no forman parte del primer incremento funcional salvo que el usuario cambie prioridades.

## 9. Estados y feedback

Mostrar de forma comprensible:
- Cargando vídeo.
- Calculando huella.
- Guardando.
- Importando/exportando.
- Error de acceso al archivo.
- Archivo no encontrado.
- Cambios pendientes.
- Importación con conflictos.

Las operaciones largas deben mostrar progreso y, cuando sea viable, permitir cancelar.
