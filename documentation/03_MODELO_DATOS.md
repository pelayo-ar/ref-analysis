# Modelo de datos — propuesta inicial

Este documento es una propuesta para debatir, no un esquema definitivo. Claude debe validar relaciones y cardinalidades antes de crear entidades o migraciones.

## 1. Principios

- Usar claves primarias estables, preferiblemente UUID para entidades que puedan intercambiarse entre instalaciones.
- No identificar etiquetas, árbitros ni clips por el texto visible.
- Separar catálogos configurables de los valores asignados a cada clip.
- Evitar duplicar información de partido en todos los clips.
- Usar borrado lógico para elementos de catálogo que ya estén referenciados.
- Definir restricciones e índices explícitos.
- No almacenar el binario de vídeo en SQLite.

## 2. Entidades candidatas

Nota de implementación: en el código las entidades usan nombres en español (`Clip`, `Partido`, `Equipo`, `Categoria`, `Competicion`, `Federacion`, `Arbitro`), según `CLAUDE.md`. Los nombres de este documento se mantienen como referencia conceptual.

### VideoClip
Representa el archivo de vídeo que se analiza o un clip exportado. Campos orientativos:
- Id (UUID).
- MatchId opcional.
- OriginalFileName.
- OriginalPath.
- CurrentFileName.
- CurrentPath.
- FileSizeBytes.
- Duration.
- ContentHashSha256 opcional.
- HashStatus (pendiente, calculando, calculado, error).
- ProcessingStatus (sin clasificar, clasificado, dudoso).
- CreatedAt, UpdatedAt.
- IsMissing / LastSeenAt si se necesita detectar archivos movidos.

La identidad lógica interna (UUID) es distinta de la huella del archivo. Si el contenido cambia, el UUID puede mantenerse como registro histórico, pero debe actualizarse la huella solo tras una operación explícita y controlada.

### Match
Representa un partido:
- Id.
- HomeTeamId.
- AwayTeamId.
- CategoryId.
- CompetitionId.
- MatchDate.
- MatchdayOrRound.
- Referee1Id opcional.
- Referee2Id opcional.
- Notes opcional.

Ningún campo es obligatorio. Invariantes: si ambos equipos están informados, deben ser distintos; si ambos árbitros están informados, deben ser distintos.

Un partido puede tener varios clips. Debe validarse si un clip puede referenciar más de un partido; inicialmente se propone uno.

### Action / ClipAnalysis
Debe decidirse si los datos de acción se guardan directamente en VideoClip o en una entidad separada. Si un archivo puede contener varias acciones, se recomienda una entidad Action/Analysis:
- Id.
- VideoClipId.
- StartTime / ActionMinute / ActionSecond.
- DecisionTypeId o referencia a etiqueta.
- Assessment.
- Comments.

Si cada archivo corresponde siempre a una única acción, puede bastar inicialmente con los campos en VideoClip. No introducir una entidad adicional hasta confirmar el flujo real.

### TagNode
Nodo configurable del árbol:
- Id.
- ParentId nullable.
- Name.
- Description.
- SortOrder.
- IsActive.
- CreatedAt, UpdatedAt.

Puede servir como grupo y como etiqueta terminal, o separar TagGroup y Tag. Elegir el diseño que simplifique consultas y validaciones. No codificar nombres de categorías en enums.

### ClipTag
Relación muchos-a-muchos entre clip/acción y etiqueta:
- ClipId o ActionId.
- TagId.
- AssignedAt.

### AttributeDefinition
Definición de atributo dinámico:
- Id.
- Name.
- Description.
- DataType.
- AppliesTo (clip, partido, árbitro u otro destino admitido).
- IsRequired.
- AllowCustomOptions.
- SortOrder.
- IsActive.

### AttributeOption
Opciones de atributos de selección:
- Id.
- AttributeDefinitionId.
- Label.
- Value estable.
- SortOrder.
- IsActive.

### AttributeValue
Valor de un atributo aplicado a una entidad:
- Id.
- AttributeDefinitionId.
- TargetId y TargetType, o relaciones tipadas separadas.
- Valor tipado o representación serializada validada.

Evitar un diseño polimórfico sin integridad referencial si se puede resolver con tablas de valores específicas o una estrategia más segura. Seleccionar el diseño tras analizar consultas y migraciones.

### Catalogues
- Team.
- Category.
- Competition.
- Federation.
- Referee.
- RefereeCategory / RefereeAccreditation si se confirma relación múltiple o historial.

### RenameTemplate
- Id.
- Name.
- Description.
- TemplateDefinition (estructura serializada versionada, no código ejecutable).
- OwnerScope (común o local).
- IsActive.
- CreatedAt, UpdatedAt.

### RenameHistory
- Id.
- VideoClipId.
- PreviousPath.
- NewPath.
- Timestamp.
- TemplateId opcional.
- Result/status.

### Collection y CollectionItem
Colecciones de clips para formación:
- Collection: Id, Name, Description, CreatedAt.
- CollectionItem: CollectionId, VideoClipId, SortOrder, Notes.

### Comment
Si se requieren comentarios múltiples:
- Id.
- VideoClipId/ActionId.
- Text.
- CreatedAt, UpdatedAt.
- AuthorLabel opcional (sin crear autenticación).

## 3. Valoración frente a estado

Mantener conceptos separados:
- Estado de procesamiento: sin clasificar, clasificado, dudoso.
- Valoración de la decisión: correcta, incorrecta, dudosa (o el conjunto final que confirme el usuario).

No reutilizar un mismo enum para ambos conceptos.

## 4. Tipos de atributos

La aplicación debe soportar texto, número, fecha, selección única, selección múltiple, booleano y valoración. Puede existir un enum técnico para los tipos de dato, ya que el conjunto de tipos de almacenamiento es cerrado; lo dinámico son las definiciones y sus opciones.

Definir validación y serialización para cada tipo. No depender de conversiones implícitas culturales; guardar fechas y números en formatos normalizados y mostrar según configuración regional española.

## 5. Índices y restricciones candidatas

- Índice en `VideoClip.ContentHashSha256`.
- Índices para `Match.MatchDate`, equipos, árbitros y competición.
- Índice en `TagNode.ParentId`.
- Restricción única en relaciones ClipTag/ActionTag.
- Restricciones para evitar nombres duplicados dentro de un mismo catálogo cuando corresponda.
- Integridad referencial para relaciones obligatorias.

## 6. Cuestiones por cerrar

1. ¿Clip = archivo, intervalo de un archivo o ambas cosas?
2. ¿Se necesita una entidad Action separada?
3. Resuelto: los árbitros se asignan al partido, no a la acción. Pendiente: qué significan los «cambios de árbitro opcionales».
4. ¿Cómo se almacenan atributos dinámicos con integridad referencial?
5. ¿Los comentarios son un campo único o entradas múltiples?
6. ¿Las categorías arbitrales tienen historial temporal?
7. ¿Se admiten clips repetidos con contenido idéntico en la biblioteca?
8. ¿Qué se hace cuando desaparece o se mueve el archivo fuente?

No generar migraciones definitivas hasta resolver las decisiones que condicionan el esquema.
