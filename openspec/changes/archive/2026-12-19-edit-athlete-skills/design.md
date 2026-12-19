# Design

## Context

Ver `proposal.md` — Why. Lo que condiciona el diseño tras `edit-my-profile`:

- `Athlete` tiene `_practicedSportRelations` (`AthleteSport` con `IsActive`), y cada relación tiene sus
  `AthleteSkill` (`SkillId`, `IsEnabled`, `DeclaredAt`). `Athlete.DeclareSkill(Skill)` lanza si la maniobra
  ya está declarada; `EnableSkill(Guid)` y `DisableSkill(Guid)` buscan la maniobra en las relaciones.
- `AthleteSkill` no tiene operación de borrado. `Ratings.AthleteSkillId` cae en cascada sobre la maniobra.
- `Skill` (catálogo) tiene `Id`, `SportId`, `Name`, `IsActive`. `ISkillRepository` está vacío de métodos.
- `GetByIdWithSportsAsync` carga relaciones y su deporte, **sin** las maniobras: incluir dos colecciones
  disparaba `MultipleCollectionIncludeWarning`, y el diseño de `edit-my-profile` dejó anotado que esta
  edición necesitaría `AsSplitQuery`.
- El catálogo `Skills` no lo crea ninguna migración; solo lo siembra el script ad-hoc
  `devops/db/seed-fake-data.sql` (30 maniobras).
- `GET /api/user/profile/me` excluye hoy las maniobras por spec; `GET /api/sports` devuelve solo
  identificador y nombre.

## Goals / Non-Goals

**Goals:**

- Declarar y retirar maniobras desde el formulario del perfil, sin perder puntuaciones ni tocar las
  maniobras de un deporte que se deja de practicar.
- Que una base recién migrada tenga catálogo que ofrecer.

**Non-Goals:**

- Mostrar puntuaciones o medias en el perfil.
- Declarar maniobras en el alta (`POST`): se hace editando después.
- Mantenimiento del catálogo por el técnico (no hay API de administración).
- Perfiles públicos y visibilidad de maniobras ante otros usuarios.

## Decisions

### 1. Las maniobras viajan en el mismo `PUT`/`GET` del perfil

`PUT /api/user/profile/me` suma `declaredSkillIds` y el `GET` suma `skills` al bloque del deportista. El
formulario ya edita todo el perfil en un guardado; un segundo contrato obligaría a dos peticiones y a dos
estados de error para la misma pantalla. Alternativa descartada: `/api/user/profile/me/skills` aparte.

`declaredSkillIds` SHALL venir en el cuerpo, aunque sea `[]`; ausente o `null` se rechaza con `400`. Si se
tratara como vacío, un cliente viejo borraría (deshabilitaría) todas las maniobras del deportista sin
avisar.

### 2. El conjunto deseado lo aplica el agregado

Se añade a `AthleteSport` una operación que recibe las maniobras deseadas de ese deporte y deja
`_declaredSkills` como el conjunto pedido: declara las que faltan, habilita las que estaban deshabilitadas y
deshabilita las que sobran. `Athlete` la expone y la delega en las relaciones **activas** cuya maniobra
aparezca en el cuerpo.

Así el handler no hace malabares con `DeclaredSkills.Any(...)` ni elige entre `DeclareSkill` y
`EnableSkill`; el invariante sigue dentro del agregado y respeta las operaciones existentes
(`AthleteSkill.Enable`/`Disable` son `internal`).

El handler valida antes de tocar: carga las maniobras pedidas con `ISkillRepository.GetByIdsReadOnlyAsync`
(nuevo; de solo lectura basta porque `AthleteSkill` guarda solo el `SkillId`) y rechaza con `400` una
desconocida o una cuyo `SportId` no esté entre los deportes practicados tras la petición.

### 3. Retirar es deshabilitar, nunca borrar

`DisableSkill` conserva la fila y sus puntuaciones; volver a declararla la habilita con el histórico. El
borrado físico está descartado porque `Ratings` cae en cascada y se perdería lo puntuado, y porque el propio
dominio no expone un borrado.

### 4. Las maniobras de un deporte que deja de practicarse no se tocan

La petición reemplaza el conjunto **de los deportes que quedan practicados**. Lo que cuelga de una relación
que queda inactiva conserva su estado, y el formulario no lo envía porque solo ofrece maniobras de los
deportes marcados.

### 5. El `GET` devuelve las maniobras habilitadas también de los deportes inactivos

Es la decisión que evita una pérdida silenciosa:

```
 tiene surf + maniobras habilitadas -> deja surf (ocultas, vivas) -> edita y vuelve a marcar surf
 si el GET no trae las maniobras de surf, el formulario las envía vacías -> el PUT las deshabilita
```

Por eso la respuesta incluye la lista de maniobras con su `sportId` aunque su deporte no esté entre los
practicados; la vista filtra por los deportes que practica y el formulario las muestra marcadas en cuanto
se marca el deporte. Es una decisión observable y está en la spec.

### 6. El catálogo de maniobras viaja en `GET /api/sports`

El formulario ya pide el catálogo de deportes; cada deporte activo incluye ahora sus maniobras activas
(`id`, `name`). Un `GET /api/skills` propio añadiría una segunda llamada para la misma lista. Se modifica la
requirement del catálogo en lugar de inventar otra capability; las maniobras inactivas no se ofrecen.

### 7. `SeedSkillsCatalog`

Migración de datos con las 30 maniobras del script (`e0000000-…`), como `SeedSportsCatalog` con los
deportes, para que cualquier entorno migrado las tenga. Como los identificadores coinciden, la sección 7 de
`devops/db/seed-fake-data.sql` se retira: sobre una base migrada chocaría con la clave primaria.

### 8. Carga con `AsSplitQuery`

`GetByIdWithSportsAsync` y `GetByIdWithSportsReadOnlyAsync` añaden los `Include` de `DeclaredSkills` →
`Skill`, y ambas usan `.AsSplitQuery()` para no formar el producto cartesiano relaciones × maniobras que
disparó el aviso de EF en el cambio anterior. La consulta pasa a ser varias consultas por clave primaria.
El handler del `PUT` usa la misma carga aunque no siempre necesite las maniobras: es el único escritor del
agregado y mantener una sola carga evita que dos métodos se desincronicen. Alternativa descartada: un
segundo método solo para maniobras.

### 9. La maniobra declarada expone su `Skill`

La respuesta necesita el nombre y el deporte de cada maniobra declarada, y `AthleteSkill` solo guarda
`SkillId`. Se añade la navegación `Skill` a `AthleteSkill` (como `AthleteSport` ya tiene `Sport`) y
`AthleteSkill.Create` recibe la `Skill` en lugar del identificador; no hay columna nueva porque la clave
foránea ya existía. Alternativa descartada: consultar el catálogo desde los casos de uso y cruzar por
identificador, que suma una consulta por petición y otro sitio que mantener de acuerdo.

### 10. Web

- `AthleteProfileEditForm`: bajo «Deportes que practicas», un grupo de chips de maniobras por cada deporte
  marcado (del catálogo de `GET /api/sports`), precargado con las habilitadas que vengan en el perfil. Al
  desmarcar un deporte su grupo desaparece y sus maniobras no se envían.
- `ProfileView`: tarjeta «Maniobras que dominas» agrupada por deporte activo, construida con las maniobras
  del perfil filtradas por los deportes que practica; estado vacío propio.
- `NavMenu`: se retira el ítem «Maniobras · Pronto»; la funcionalidad ya vive en `/profile`.

## Risks / Trade-offs

- **Datos ocultos viajan en el `GET`**: las maniobras de deportes inactivos van en la respuesta aunque la
  vista no las pinte. Es información del propio usuario y está especificado; cualquier otro consumidor debe
  filtrar por deporte practicado.
- **`AsSplitQuery` con dos `Include`**: seguro aquí porque se carga un único agregado por identificador, sin
  paginación ni ordenación que pueda quedar inconsistente entre consultas.
- **Cuerpo sin `declaredSkillIds`** devuelve `400` en vez de borrar maniobras; el formulario web siempre lo
  envía, vacío si no hay ninguna marcada.
- **Doble fuente del catálogo** hasta que se limpie el script SQL: si se olvida retirar su sección 7, la
  ejecución sobre una base migrada falla por clave duplicada.

## Migration Plan

1. Migración `SeedSkillsCatalog` (solo datos, sin cambio de esquema): inserta las maniobras y las borra en
   `Down`.
2. Aplicar con `dotnet ef database update`.
3. Reversión: el `Down` elimina las maniobras sembradas; solo es seguro si nadie las ha declarado.
