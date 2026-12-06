# Proposal

## Why

Hoy el perfil solo se puede crear, nunca corregir: `POST /api/user/profile/me` se ofrece una única vez y
`Athlete.UpdateProfile` está escrito pero solo lo usa el alta. Un deportista que se equivoca en la fecha de
nacimiento, cambia de ciudad o empieza a practicar otro deporte no tiene ninguna salida, y la propia página
`/profile` lo anuncia con un pie que promete la edición "más adelante". Al mismo tiempo, quitar un deporte
hoy exigiría borrar la relación y dejaría sin sitio las maniobras ya declaradas y sus puntuaciones.

## What Changes

- Nuevo `PUT /api/user/profile/me` para que el deportista actualice biografía, país, ciudad, fecha de
  nacimiento y los deportes que practica. Devuelve `200` con la misma forma que la consulta.
- La fecha de nacimiento pasa a ser editable y arrastra la misma regla de mayoría de edad que el alta.
- **BREAKING** (esquema): la relación deportista–deporte deja de ser una tabla implícita y pasa a ser una
  entidad con estado (`AthleteSport`). Quitar un deporte lo desactiva en lugar de borrar la fila, y
  `AthleteSkill` cuelga de esa relación en vez de colgar del deportista: la regla "solo se declaran
  maniobras de deportes que se practican" pasa a estar garantizada por el esquema.
- Desactivar un deporte no toca sus maniobras: siguen conservadas con su propio estado y sus puntuaciones.
  Mientras el deporte está inactivo no se muestran ni se pueden puntuar; al reactivarlo vuelven a verse,
  salvo las que el deportista hubiera deshabilitado por su cuenta.
- El cliente web gana el botón «Editar perfil» en `/profile` y el formulario de edición; desaparece el pie
  que anunciaba la funcionalidad como pendiente.
- Queda fuera, por decisión del propietario: editar nombre, apellidos, foto o el perfil de escuela, y
  traducir los mensajes de error del API (llegarán con el futuro endpoint de claves de traducción).

## Capabilities

### Modified Capabilities

- `profile`: nuevo requisito de edición del perfil propio, con la semántica de qué significa dejar de
  practicar un deporte y qué ocurre con sus maniobras y puntuaciones.

## Impact

- **Domain**: `Athlete` (relación con deportes y proyección de maniobras), nueva entidad `AthleteSport`,
  `AthleteSkill` (pasa a colgar de la relación), `Athlete.ChangeDateOfBirth`.
- **Persistence**: `AthleteConfiguration` y `AthleteSkillConfiguration`, nueva `AthleteSportConfiguration`,
  migración con recreación de `AthleteSports` y recolocación de la clave de `AthleteSkills`.
- **Application**: `UpdateMyProfileCommand` con su validador y handler, contrato
  `IAthleteRepository.GetByIdWithSportsAsync` (rastreado con deportes y maniobras).
- **Api**: `PUT /api/user/profile/me` en `UserProfileController`.
- **Web**: `IProfileService`/`HttpProfileService`, nuevo `AthleteProfileEditForm`, `MyProfile.razor`.
- **Docs**: `openspec/specs/domain.md` gana la regla de qué significa dejar de practicar un deporte.
