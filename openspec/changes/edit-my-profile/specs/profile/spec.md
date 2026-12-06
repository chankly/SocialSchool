# Spec Delta

## ADDED Requirements

### Requirement: Editar el perfil propio

El usuario autenticado con perfil de deportista SHALL poder actualizar con `PUT /api/user/profile/me` su
biografía, país, ciudad, fecha de nacimiento y los deportes que practica. La API SHALL devolver `200 OK` con
el perfil actualizado, con la misma forma que la consulta, de modo que el cliente pueda sustituir sus datos
sin una segunda petición.

El cuerpo SHALL reemplazar los deportes practicados por el conjunto recibido: los que no lleguen quedan como
no practicados y los que lleguen se practican. Un deporte que se deja de practicar SHALL NOT aparecer en el
perfil ni en su bloque de deportes, y volver a enviarlo SHALL devolverlo a la vista. El nick SHALL permanecer
inmutable, y el nombre, los apellidos y la foto SHALL NOT poder modificarse por esta vía.

La API SHALL rechazar con `400 Bad Request` un cuerpo inválido, una fecha de nacimiento que no acredite la
mayoría de edad, un deporte que no exista en el catálogo, una cuenta de escuela y una cuenta que todavía no
tenga perfil. SHALL dejar que una petición sin token válido reciba `401 Unauthorized`, y SHALL NOT crear un
perfil ni ninguna otra entidad cuando rechaza la petición.

#### Scenario: Deportista actualiza sus datos

- **WHEN** un deportista con perfil envía con `PUT` una nueva biografía, país, ciudad y fecha de nacimiento
- **THEN** la API responde `200` con el perfil actualizado y la consulta posterior devuelve esos mismos valores

#### Scenario: Se añade un deporte

- **WHEN** el deportista envía un conjunto de deportes que incluye uno que no practicaba
- **THEN** la respuesta incluye ese deporte entre los que practica

#### Scenario: Se deja de practicar un deporte

- **WHEN** el deportista envía un conjunto de deportes que ya no incluye uno de los que practicaba
- **THEN** la respuesta ya no lo incluye y la cuenta conserva lo que tuviera asociado a ese deporte

#### Scenario: Se vuelve a practicar un deporte

- **WHEN** el deportista vuelve a enviar un deporte que había dejado de practicar
- **THEN** el deporte aparece de nuevo en su perfil

#### Scenario: Fecha de nacimiento que no acredita la mayoría de edad

- **WHEN** el deportista envía una fecha de nacimiento posterior a la que le daría 18 años
- **THEN** la API responde `400` y el perfil conserva los valores que tenía

#### Scenario: Deporte inexistente

- **WHEN** el deportista envía un identificador que no corresponde a ningún deporte del catálogo
- **THEN** la API responde `400` y no cambia ningún deporte

#### Scenario: Cuenta de escuela

- **WHEN** una escuela con perfil envía el cuerpo de edición del deportista
- **THEN** la API responde `400` y no modifica el perfil de la escuela

#### Scenario: Cuenta sin perfil

- **WHEN** una cuenta autenticada que todavía no tiene perfil envía el cuerpo de edición
- **THEN** la API responde `400` y no crea el perfil

#### Scenario: Petición sin token

- **WHEN** llega una petición de edición sin token válido
- **THEN** la API responde `401 Unauthorized` y el perfil no se modifica
