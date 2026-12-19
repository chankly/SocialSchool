# Proposal

## Why

Tras `edit-my-profile` el deportista puede corregir sus datos y sus deportes, pero no puede declarar ni
retirar las maniobras que domina, que es lo que se puntúa: sin maniobras declaradas el nivel técnico del
perfil queda vacío y el catálogo que mantiene el técnico no sirve para nada. El dominio ya modela la
declaración y su borrado suave —deshabilitar conserva las puntuaciones—, así que falta el contrato y la
interfaz, no el modelo.

## What Changes

- `PUT /api/user/profile/me` recibe también los identificadores de las maniobras declaradas. El conjunto
  enviado reemplaza al de los deportes que quedan practicados: declarar una maniobra nueva la declara,
  volver a marcar una deshabilitada la habilita y desmarcarla la deshabilita sin borrar sus puntuaciones.
  Las maniobras de un deporte que sale del conjunto **no se tocan**.
- `GET /api/user/profile/me` devuelve las maniobras habilitadas del deportista con su deporte, también las
  de los deportes que ha dejado, para que el formulario no las olvide al retomarlos. La tarjeta del perfil
  solo muestra las de los deportes que practica.
- `GET /api/sports` incluye las maniobras activas de cada deporte, para que el formulario pueda ofrecerlas.
- Migración `SeedSkillsCatalog` con las maniobras de cada deporte, como `SeedSportsCatalog`; la sección de
  maniobras de `devops/db/seed-fake-data.sql` se retira para no chocar con ella.
- El cliente web añade la tarjeta «Maniobras que dominas» a la vista del perfil, las maniobras del deporte
  marcado al formulario de edición, y retira el ítem «Maniobras · Pronto» del menú.
- Las puntuaciones no se muestran todavía: esta entrega solo permite declarar y retirar maniobras.

## Capabilities

### Modified Capabilities

- `profile`: nueva requirement para declarar y retirar maniobras; se modifica «El tipo de cuenta determina
  el contenido» para incluir las maniobras declaradas en el perfil propio, y «Catálogo de deportes para el
  formulario» para incluir las maniobras activas de cada deporte.

## Impact

- **Domain**: método en `AthleteSport` para aplicar el conjunto deseado de maniobras; sin cambios de modelo.
- **Application**: `UpdateMyProfileCommand` con las maniobras, handler, modelos de respuesta con las
  maniobras, `ISkillRepository.GetByIdsReadOnlyAsync`.
- **Persistence**: carga del agregado con maniobras y `AsSplitQuery`, repositorio de maniobras, migración
  `SeedSkillsCatalog`.
- **Api**: `UserProfileController` (misma ruta) y `SportsController` con las maniobras por deporte.
- **Web**: `ISportsService`/`HttpSportsService`, modelos de perfil, `AthleteProfileEditForm`, `ProfileView`,
  `NavMenu`.
- **Datos**: `devops/db/seed-fake-data.sql` pierde su bloque de maniobras del catálogo.
