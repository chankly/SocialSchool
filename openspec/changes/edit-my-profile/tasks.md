# Tasks

## 1. Dominio

- [x] 1.1 Crear `Domain/Entities/Athletes/AthleteSport.cs`: entidad hija con `Id`, `AthleteId`, `SportId`, `IsActive`, constructor privado, factory `internal static Create(Athlete, Sport)` y `Activate`/`Deactivate`. Verificación: `dotnet build src/HSoft.SocialSchool.Domain` sin errores.
- [x] 1.2 Mover `DeclareSkill`, `FindDeclaredSkill`, `EnableSkill` y `DisableSkill` a `AthleteSport`, exponer desde `Athlete` solo los deportes activos como "deportes que practica" y las maniobras como proyección de sus relaciones. Verificación: compila y `findstr` de `_practicedSports`/`_declaredSkills` solo aparece dentro del agregado.
- [x] 1.3 Sustituir `RemovePracticedSport` por `StopPracticingSport`/`StartPracticingSport` y añadir `ChangeDateOfBirth` con la guarda de mayoría de edad compartida con `Create`. Verificación: compila y la comprobación de los 18 años aparece en un único método privado.
- [x] 1.4 Añadir a `openspec/specs/domain.md` qué significa dejar de practicar un deporte: relación conservada, maniobras y puntuaciones conservadas, y visibilidad conjuntiva con el estado de cada maniobra. Verificación: la ficha de `Athlete`, la de `AthleteSkill` y las invariantes globales lo recogen.

## 2. Persistencia

- [x] 2.1 Crear `AthleteSportConfiguration` (tabla `AthleteSports`, clave, único `(AthleteId, SportId)`, claves foráneas) y ajustar `AthleteConfiguration` y `AthleteSkillConfiguration` al nuevo dueño de la colección. Verificación: compila y la API arranca sin errores de configuración del modelo.
- [x] 2.2 Escribir a mano la migración `AddAthleteSportRelation` en el orden del diseño: crear la tabla nueva, copiar los pares con `IsActive = 1`, rellenar `AthleteSkills.AthleteSportId`, y solo entonces soltar la tabla anterior. Verificación: `dotnet ef migrations script --project src/HSoft.SocialSchool.Persistence --startup-project src/HSoft.SocialSchool.Api` muestra esa secuencia y ningún `DROP` anterior a la copia.
- [x] 2.3 Añadir `IAthleteRepository.GetByIdWithSportsAsync` y su implementación rastreada con `Include` de deportes y maniobras. Verificación: compila y el método no usa `AsNoTracking`.
- [x] 2.4 Actualizar `QWEN.md`: 19 entidades y 19 configuraciones, la migración nueva en la lista y la dependencia de `AthleteSkill` con la relación de deporte. Verificación: los números coinciden con `findstr` de `class .* : Entity` y de `IEntityTypeConfiguration`.

## 3. Aplicación

- [x] 3.1 Crear `UpdateMyProfileCommand` y el modelo de entrada con biografía, país, ciudad, fecha de nacimiento y deportes. Verificación: compila y el mensaje no lleva ni nick ni datos de escuela.
- [x] 3.2 Crear `UpdateMyProfileCommandValidator`: campos obligatorios, biografía de 500 caracteres como máximo y mayoría de edad. Verificación: compila y el validador se descubre por assembly, sin registro manual.
- [x] 3.3 Crear `UpdateMyProfileCommandHandler`: cuenta por `sub`, perfil rastreado, `400` sin perfil y para escuela, `400` por deporte inexistente, reemplazo del conjunto de deportes, `ChangeDateOfBirth` y `UpdateProfile` con los valores que no cambian. Verificación: compila y el handler no llama a `SaveChanges` ni lanza excepciones para fallos esperados.

## 4. API

- [x] 4.1 Añadir `PUT /api/user/profile/me` en `UserProfileController`, con comentarios XML y `[ProducesResponseType]` para `200`, `400` y `401`. Verificación: compila y la operación aparece en Swagger con sus códigos.

## 5. Cliente web

- [x] 5.1 Añadir `UpdateAthleteProfileAsync` a `IProfileService` y `HttpProfileService`, con `PUT` y reutilización de `ProfileSaveResult` para los fallos. Verificación: compila y un `400` se traduce a un mensaje mostrable sin filtrar detalles técnicos.
- [x] 5.2 Crear `Components/Profile/AthleteProfileEditForm.razor` con los cinco campos, el catálogo de deportes y los estados de envío y error. Verificación: compila y el formulario no ofrece nick, nombre, apellidos ni foto.
- [x] 5.3 En `Pages/Profile/MyProfile.razor`, añadir el botón «Editar perfil», alternar con la vista, aplicar el perfil devuelto al estado compartido y retirar el pie que anuncia la edición como pendiente. Verificación: compila y `findstr` de "llegará más adelante" no devuelve nada.
- [x] 5.4 Actualizar en `README-frontend.md` la fila de `/profile` para describir la edición. Verificación: la descripción nombra la edición y no códigos ni rutas del API.

## 6. Verificación de conjunto

- [x] 6.1 Compilar la solución completa con `dotnet build HSoft.SocialSchool.slnx`. Verificación: sin errores ni avisos nuevos.
- [x] 6.2 Validar el cambio con `openspec validate edit-my-profile --strict`. Verificación: sin hallazgos.
- [ ] 6.3 Recorrido manual con sesión: cambiar ciudad y biografía, quitar un deporte, comprobar que desaparece del perfil, volver a añadirlo y comprobar que reaparece; enviar una fecha de nacimiento de menor de edad y comprobar el `400`; comprobar que una cuenta de escuela recibe `400`. Verificación: el perfil conserva lo anterior en cada rechazo.
