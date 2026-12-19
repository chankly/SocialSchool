# Tasks

## 1. Dominio

- [x] 1.1 Añadir la navegación `Skill` a `AthleteSkill`, con `Create(AthleteSport, Skill)` en lugar del identificador, y pasar la maniobra desde `AthleteSport`. Verificación: `dotnet build src\HSoft.SocialSchool.Domain` sin errores.
- [x] 1.2 Sustituir `DeclareSkill`, `EnableSkill` y `DisableSkill` de `Athlete` y `AthleteSport` por `ApplyDeclaredSkills(IEnumerable<Skill> desired)`: declara lo que falta, habilita lo deshabilitado, deshabilita lo que sobra, y rechaza una maniobra que no pertenece a ninguna relación activa. Verificación: compila y `findstr /c:"DeclareSkill(" src\HSoft.SocialSchool.Domain\Entities\Athletes\*.cs` no devuelve nada.

## 2. Persistencia

- [x] 2.1 `AthleteSkillConfiguration` usa la navegación `HasOne(athleteSkill => athleteSkill.Skill)` sobre la clave que ya existía. Verificación: compila y el snapshot del modelo no cambia (sin migración de esquema).
- [x] 2.2 `AthleteRepository`: las dos cargas con deportes incluyen `DeclaredSkills` → `Skill` y usan `AsSplitQuery()` para no formar el producto cartesiano. Verificación: compila y ambos métodos contienen los `Include` nuevos y `AsSplitQuery`.
- [x] 2.3 Añadir `ISkillRepository.GetByIdsReadOnlyAsync(IReadOnlyList<Guid>, CancellationToken)` y su implementación en `SkillRepository`. Verificación: compila.
- [x] 2.4 Crear la migración `SeedSkillsCatalog` e insertar las 30 maniobras del catálogo (mismos identificadores y nombres que el script) con su `Down` correspondiente. Verificación: `dotnet ef migrations script AddAthleteSportRelation SeedSkillsCatalog --project src\HSoft.SocialSchool.Persistence --startup-project src\HSoft.SocialSchool.Api` muestra las sentencias de inserción.
- [x] 2.5 Retirar la sección del catálogo de maniobras de `devops/db/seed-fake-data.sql` y ajustar los totales de cabecera. Verificación: `findstr /c:"INSERT INTO" devops\db\seed-fake-data.sql` no muestra ninguna línea de `Skills` y el bloque de `AthleteSkills` sigue igual.
- [x] 2.6 Actualizar `QWEN.md`: las seis migraciones con `SeedSkillsCatalog` (sin aplicar) y la navegación `Skill` de `AthleteSkill`. Verificación: el texto coincide con `src\HSoft.SocialSchool.Persistence\Migrations\*_SeedSkillsCatalog.cs`.

## 3. Aplicación

- [x] 3.1 `UpdateMyProfileCommand` gana `DeclaredSkillIds` (obligatorio en el cuerpo, puede ser vacío) y su validador lo exige con `NotNull`. Verificación: compila y el comando ya no puede omitirlo sin fallar la validación.
- [x] 3.2 Añadir el modelo `SkillResponse` (`Id`, `Name`, `SportId`), ampliar `AthleteProfileResponse` con `Skills` y rellenarlas en `ProfileResponseFactory.ForAthlete` con las maniobras habilitadas, también las de deportes inactivos. Verificación: compila.
- [x] 3.3 `GetSportsQuery` devuelve cada deporte activo con sus maniobras activas (identificador y nombre), en un modelo de catálogo propio. Verificación: compila.
- [x] 3.4 `UpdateMyProfileCommandHandler`: carga las maniobras pedidas con `ISkillRepository.GetByIdsReadOnlyAsync`, rechaza con fallo una desconocida o una cuyo deporte no esté entre los practicados, aplica el conjunto en las relaciones activas y deja intactas las de los deportes que salen. Verificación: compila y el handler sigue sin llamar a `SaveChanges`.
- [x] 3.5 Adaptar los dobles de los tests al contrato nuevo y añadir a `UpdateMyProfileCommandHandlerTests` los casos de declarar, retirar (deshabilita sin borrar), volver a declarar, deporte que sale sin tocar sus maniobras, maniobra desconocida, maniobra de deporte no practicado y cuerpo sin maniobras. Verificación: `dotnet test tests\HSoft.SocialSchool.Api.IntegrationTests\HSoft.SocialSchool.Api.IntegrationTests.csproj --filter UpdateMyProfile` en verde.

## 4. API

- [x] 4.1 Actualizar los comentarios XML de `UserProfileController.PUT` (maniobras en el cuerpo y sus `400`) y el tipo de respuesta de `SportsController` con las maniobras. Verificación: la solución compila y Swagger muestra el `PUT` y el catálogo con maniobras.

## 5. Cliente web

- [x] 5.1 Ampliar los modelos: `SportResponse` del catálogo con sus maniobras y el bloque de perfil con `Skills`. Verificación: compila.
- [x] 5.2 `UpdateAthleteProfileRequest`, su validador y `HttpProfileService` envían `declaredSkillIds`. Verificación: compila y el `PUT` incluye la lista aunque esté vacía.
- [x] 5.3 `AthleteProfileEditForm`: chips de maniobras por cada deporte marcado, precargados con las habilitadas del perfil; al desmarcar un deporte se ocultan y no se envían. Verificación: compila y el formulario no ofrece maniobras de deportes sin marcar.
- [x] 5.4 `ProfileView`: tarjeta «Maniobras que dominas» agrupada por deporte practicado, con estado vacío cuando no hay ninguna. Verificación: compila y no muestra maniobras de deportes que no practica.
- [x] 5.5 Retirar el ítem «Maniobras · Pronto» de `NavMenu.razor`. Verificación: `findstr /c:"Maniobras" src\HSoft.SocialSchool.Web\Components\Layout\NavMenu.razor` no devuelve nada.
- [x] 5.6 Actualizar `README-frontend.md`: fila de `/profile`, descripción de `IProfileService` y `ISportsService`, y retirar el catálogo de maniobras de «Fuera de alcance». Verificación: las tres menciones están al día.

## 6. Verificación de conjunto

- [x] 6.1 Compilar la solución con `dotnet build HSoft.SocialSchool.slnx` y ejecutar `dotnet test HSoft.SocialSchool.slnx`; el único fallo admitido es el de audiencia ya conocido. Verificación: sin errores nuevos.
- [x] 6.2 Validar el cambio con `openspec validate edit-athlete-skills --strict`. Verificación: sin hallazgos.
- [ ] 6.3 Recorrido manual con sesión tras aplicar `SeedSkillsCatalog`: declarar una maniobra, retirarla, comprobar que el perfil la oculta, volver a declararla y ver que reaparece; quitar un deporte con maniobras y retomarlo; enviar una maniobra desconocida y una de un deporte no practicado y comprobar el `400`. Verificación: el perfil conserva lo anterior en cada rechazo.
