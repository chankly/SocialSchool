# Design

## Context

Ver `proposal.md` — Why. Lo que condiciona el diseño:

- `Athlete.UpdateProfile` existe y solo lo usa el alta: recibe nombre, apellidos, país, ciudad, biografía y
  foto, y **no** recibe la fecha de nacimiento.
- Los deportes practicados son un muchos-a-muchos implícito (`UsingEntity<Dictionary<string, object>>`,
  tabla `AthleteSports`), sin ninguna columna propia.
- `AthleteSkill` cuelga del deportista (`AthleteId`) y guarda `SkillId`, `IsEnabled` y `DeclaredAt`;
  `Ratings.AthleteSkillId` apunta a esa maniobra y `Skill.SportId` es quien dice a qué deporte pertenece.
- Solo existe la carga `GetByIdWithSportsReadOnlyAsync` y es `AsNoTracking`. `BaseRepository.GetById` rastrea
  pero usa `FindAsync` sin `Include`, y el lazy loading está desactivado.
- No hay ninguna maniobra declarada ni puntuación en la base, y `DeclaredSkills` no tiene más lector que el
  propio agregado.

## Goals / Non-Goals

**Goals:**

- Editar los cinco campos sin abrir una segunda puerta de escritura para los mismos datos.
- Que dejar de practicar un deporte no destruya maniobras ni puntuaciones, y que volver a practicarlo las
  devuelva a la vista.
- Que el invariante "solo hay maniobras de deportes que se practican" no dependa de que cada caso de uso se
  acuerde de comprobarlo.

**Non-Goals:**

- Editar nombre, apellidos, foto o cualquier dato del perfil de escuela.
- Traducir los mensajes de error: siguen en inglés hasta que exista el endpoint de claves.
- Concurrencia optimista: dos pestañas abiertas, gana la última escritura.
- Llevar histórico de cuándo se empezó o se dejó un deporte.

## Decisions

### 1. `PUT` que reemplaza el subconjunto editable

El cuerpo lleva biografía, país, ciudad, fecha de nacimiento y el conjunto de deportes, sin nick ni nombres.
La respuesta es `200` con la misma forma que la consulta, para que el cliente sustituya su estado sin un
segundo viaje.

Alternativas descartadas: `PATCH` parcial (obligaría a distinguir "campo ausente" de "campo a null", y
biografía y foto son anulables); un `POST` de acción por campo (más rutas para el mismo formulario).

El reemplazo encaja porque la operación de deportes es idempotente por naturaleza: activar lo que falta y
desactivar lo que sobra produce siempre el conjunto enviado.

### 2. La fecha de nacimiento entra por `ChangeDateOfBirth`

`UpdateProfile` no la recibe y no se la añade: mezclaría el alta con la edición y arrastraría seis parámetros
donde se usan tres. El método nuevo comparte con `Create` una guarda privada de mayoría de edad, para que la
regla viva en un solo sitio; sin ella, el `PUT` permitiría rejuvenecer la cuenta.

### 3. Los deportes practicados son una relación con estado

`AthleteSport` pasa a ser entidad hija (`Id`, `AthleteId`, `SportId`, `IsActive`) con clave única
`(AthleteId, SportId)`, y `AthleteSkill` cuelga de ella (`AthleteSportId` en lugar de `AthleteId`). Dejar de
practicar es `IsActive = false`; volver a practicar es `IsActive = true`.

Consecuencia buscada: el invariante deja de ser código y pasa a ser esquema —no existe una maniobra sin la
relación de deporte a la que pertenece—, y el `PUT` pierde todas sus ramas de error para los deportes.

Alternativas descartadas, en el orden en que se consideraron:

- **Rechazar la retirada cuando hay maniobras** (lo acordado primero): correcto, pero obligaba a consultar
  `Skill.SportId` desde el caso de uso, a un `GetByIdsReadOnlyAsync` nuevo en `ISkillRepository` y a un `400`
  que el usuario no puede resolver salvo deshaciendo algo que la interfaz ni siquiera ofrece.
- **Quitar el deporte y deshabilitar sus maniobras**: pisa una decisión del deportista y deja el estado de la
  maniobra como efecto colateral de otra operación.
- **Mantener `SkillId` suelto y comprobar en el caso de uso**: deja el invariante en manos de cada llamador.

### 4. Dos banderas independientes, visibilidad conjuntiva

`AthleteSport.IsActive` dice si se practica ahora; `AthleteSkill.IsEnabled` dice si el deportista sigue
reclamando la maniobra. Desactivar un deporte **no escribe** en sus maniobras. Una maniobra se ve y se puede
puntuar solo si su deporte está activo y ella misma está habilitada, de modo que reactivar el deporte devuelve
a la vista lo que estaba habilitado y respeta lo que el usuario había deshabilitado.

### 5. Carga rastreada con las relaciones de deporte

Se añade `IAthleteRepository.GetByIdWithSportsAsync`, rastreado y con la colección de relaciones de deporte y
su deporte incluidos. La carga existente es de solo lectura y `GetById` no trae deportes: editar con
cualquiera de las dos haría que los borrados no surtieran efecto y que las altas intentaran insertar
relaciones que ya existen.

Las maniobras **no** se incluyen: editar deportes no las toca y cargar dos colecciones en la misma consulta
multiplica las filas —EF avisa con `MultipleCollectionIncludeWarning`—. Cuando exista la edición de
maniobras necesitará su propia carga, probablemente con `AsSplitQuery`.

### 6. `400` para los estados que impiden editar

Cuenta sin perfil y cuenta de escuela responden `400`, igual que el alta rechaza con `400` un bloque que no
corresponde al tipo de cuenta. `404` diría que el recurso no existe —y el recurso es la propia cuenta, que
existe—; `409` sería más preciso semánticamente, pero introduce un código nuevo en un endpoint que ya habla
con dos.

### 7. La edición es un componente propio en el cliente

`AthleteProfileEditForm` nuevo, no un parámetro `Mode` dentro de `AthleteProfileForm`. El de alta lleva nick,
nombres, foto y un copy que dice "estos datos se guardan una sola vez"; esconder la mitad de sus campos y
cambiar sus textos dejaría seis condicionales en un archivo que ya tiene dos responsabilidades. Se comparte el
grid de deportes, el manejo de `ProfileSaveResult` y `ProfileState.ApplyProfile`.

En `/profile`, el botón «Editar perfil» sustituye la vista por el formulario y al guardar se vuelve a la vista
con un aviso de confirmación.

## Risks / Trade-offs

- **La migración recrea `AthleteSports`.** EF tiende a generar un `DROP`/`CREATE` al convertir una tabla
  implícita en entidad; en `dv` eso borraría los pares existentes → escribir la migración a mano: crear la
  tabla nueva, copiar los pares con `IsActive = 1`, recolocar `AthleteSkills.AthleteSportId` y solo entonces
  soltar la anterior. El `Down` pierde el estado de las relaciones, así que revertir solo es seguro sin datos.
- **`AthleteSkills` cambia de clave foránea.** Cualquier fila existente necesita `AthleteSportId` derivado de
  `AthleteId` + el deporte de su `Skill`. Hoy se espera cero filas, pero la migración lo resuelve igual.
- **`BaseRepository.Update` copia valores sobre la instancia rastreada.** Con la colección cargada el resultado
  es el esperado; sin ella, EF interpretaría las relaciones como nuevas. Queda cubierto por la carga rastreada
  de la decisión 5 y por una tarea de verificación explícita.
- **Otros lectores de los deportes practicados** podrían listar los inactivos → el agregado expone solo los
  activos como "deportes que practica" y deja las relaciones completas para uso interno.
- **`DeclareSkill` cambia de dueño** (`AthleteSport`), y hoy no tiene llamadores: el riesgo es de compilación,
  no de comportamiento.

## Migration Plan

1. Migración `AddAthleteSportRelation` con el orden descrito (tabla nueva, copia, recolocación, borrado de la
   anterior) y los índices `(AthleteId, SportId)` único y `(AthleteSportId, SkillId)` único.
2. Desplegar API y cliente juntos; el `PUT` es aditivo, así que un cliente antiguo sigue funcionando con el
   `GET` y el `POST`.
3. Reversión: `database update` a la migración anterior solo si no hay relaciones con estado que perder.
