# Perfil

## Purpose

Permite al usuario autenticado consultar el perfil de su propia cuenta —deportista o escuela— y saber si
todavía lo tiene pendiente de rellenar, que es lo que decide si la aplicación le muestra el perfil o el
formulario de alta.

## Requirements

### Requirement: Consulta del perfil propio

La API SHALL exponer `GET /api/user/profile/me` para que el usuario autenticado consulte su propio
perfil. El endpoint SHALL identificar al usuario por la identidad externa del token (`sub`) y SHALL
devolver `200 OK` con los datos del perfil cuando exista, `204 No Content` cuando no exista perfil
—tanto si la cuenta de negocio todavía no se ha materializado como si existe sin perfil rellenado— y
SHALL dejar que una petición sin token válido reciba `401 Unauthorized`. SHALL NOT usar `404` para
"todavía no hay perfil", porque ese estado no es un error.

#### Scenario: Perfil existente
- **WHEN** un usuario autenticado con perfil llama a `GET /api/user/profile/me`
- **THEN** la API responde `200 OK` con el perfil de su cuenta

#### Scenario: Cuenta sin perfil
- **WHEN** un usuario autenticado cuya cuenta de negocio existe pero no tiene perfil llama al endpoint
- **THEN** la API responde `204 No Content`, sin cuerpo

#### Scenario: Sin cuenta de negocio
- **WHEN** un usuario autenticado cuya cuenta de negocio todavía no existe llama al endpoint
- **THEN** la API responde `204 No Content` y no un error

#### Scenario: Petición sin token
- **WHEN** llega una petición al endpoint sin token válido
- **THEN** la API responde `401 Unauthorized` y el endpoint no se ejecuta

### Requirement: El tipo de cuenta determina el contenido

La respuesta SHALL indicar el tipo de cuenta y SHALL incluir únicamente el bloque correspondiente a ese
tipo: los datos del deportista con los deportes que practica y sus maniobras declaradas habilitadas, o los
datos de la escuela. El tipo SHALL obtenerse de la cuenta almacenada, no de un claim del token. La respuesta
SHALL NOT incluir colecciones que no forman parte del perfil: asistencias ni servicios de la escuela. Cada
maniobra SHALL indicar el deporte al que pertenece, y SHALL incluirse también la de los deportes que el
deportista ha dejado de practicar si sigue habilitada, para que el formulario no la olvide al retomar el
deporte.

#### Scenario: Cuenta de deportista
- **WHEN** el usuario autenticado es un deportista con perfil
- **THEN** la respuesta incluye su nombre, apellidos, fecha de nacimiento, país, ciudad, foto, biografía, los deportes que practica y sus maniobras declaradas habilitadas, y no incluye el bloque de escuela

#### Scenario: Cuenta de escuela
- **WHEN** el usuario autenticado es una escuela con perfil
- **THEN** la respuesta incluye su nombre, logo, deporte, descripción, país, ciudad y datos de contacto, y no incluye el bloque de deportista

#### Scenario: Deportista con maniobras de un deporte que dejó
- **WHEN** el usuario autenticado es un deportista que dejó de practicar un deporte con maniobras habilitadas
- **THEN** la respuesta no incluye ese deporte entre los que practica pero sí sus maniobras, con el deporte al que pertenecen

#### Scenario: Deportista con una maniobra deshabilitada
- **WHEN** el deportista tiene una maniobra declarada pero deshabilitada
- **THEN** la respuesta no incluye esa maniobra

### Requirement: Ningún perfil ajeno

El endpoint SHALL devolver exclusivamente el perfil del usuario identificado por el token. SHALL NOT
aceptar ningún parámetro que permita consultar el perfil de otra cuenta. La consulta de perfiles ajenos
SHALL resolverse en los endpoints de perfil público, sujetos a las reglas de visibilidad del producto.

#### Scenario: Intento de consultar otro perfil
- **WHEN** un usuario autenticado llama al endpoint añadiendo un identificador de otra cuenta como parámetro
- **THEN** el endpoint lo ignora y devuelve su propio perfil o `204`, nunca el de la otra cuenta

### Requirement: Completar el perfil propio

El usuario autenticado cuya cuenta no tiene perfil SHALL poder crearlo con `POST /api/user/profile/me`,
enviando su nick y los datos del tipo de su cuenta. La API SHALL devolver `200 OK` con el perfil creado,
con la misma forma que la consulta. SHALL rechazar con `400 Bad Request` un cuerpo que no traiga
exactamente un bloque de perfil, un bloque que no corresponda al tipo de la cuenta, un nick que ya esté en
uso, una fecha de nacimiento que no acredite la mayoría de edad o un deporte que no exista. La API SHALL
fijar el nick en ese momento y SHALL usar el identificador de la cuenta para el perfil.

#### Scenario: Deportista completa su perfil
- **WHEN** un deportista sin perfil envía su nick, sus datos y los deportes que practica
- **THEN** la API crea el perfil, devuelve `200` con el bloque `athlete` y a partir de ahí la consulta del perfil contesta `200`

#### Scenario: Escuela completa su perfil
- **WHEN** una escuela sin perfil envía su nick, su nombre, su deporte y sus datos de contacto
- **THEN** la API crea el perfil, conserva el estado pendiente de validación y devuelve `200` con el bloque `school`

#### Scenario: Bloque que no corresponde al tipo de cuenta
- **WHEN** una cuenta de escuela envía el bloque de deportista, o al contrario
- **THEN** la API responde `400` y no crea nada

#### Scenario: Nick ocupado
- **WHEN** el nick enviado ya pertenece a otra cuenta
- **THEN** la API responde `400` con un detalle que identifica el nick, y no crea nada

#### Scenario: Deportista menor de edad
- **WHEN** la fecha de nacimiento enviada no acredita los 18 años
- **THEN** la API responde `400` y no crea nada

### Requirement: Catálogo de deportes para el formulario

La API SHALL exponer `GET /api/sports` para que el formulario pueda ofrecer los deportes del catálogo junto
con sus maniobras. La respuesta SHALL incluir los deportes activos con su identificador, su nombre y sus
maniobras activas con su identificador y su nombre, y SHALL NOT incluir los deportes ni las maniobras
inactivos. La consulta SHALL requerir usuario autenticado.

#### Scenario: Catálogo disponible
- **WHEN** un usuario autenticado consulta el catálogo
- **THEN** recibe la lista de deportes activos con su identificador, su nombre y las maniobras activas de cada uno

#### Scenario: Maniobra inactiva
- **WHEN** un deporte tiene maniobras y alguna está inactiva
- **THEN** el catálogo no incluye esa maniobra entre las del deporte

### Requirement: Declarar y retirar maniobras

El usuario autenticado con perfil de deportista SHALL poder declarar y retirar las maniobras que domina con
`PUT /api/user/profile/me`, enviando junto a los datos del perfil el conjunto de maniobras que quiere tener
habilitadas. La API SHALL devolver `200 OK` con el perfil actualizado, incluida la lista de maniobras en el
bloque del deportista.

El cuerpo SHALL incluir el conjunto de maniobras, aunque esté vacío, y el conjunto SHALL reemplazar a las
maniobras habilitadas de cada deporte que el deportista practique tras la petición: una maniobra que llega y
no estaba declarada SHALL quedar declarada, una que llega y estaba deshabilitada SHALL quedar habilitada, y
una declarada que no llega SHALL quedar deshabilitada. Retirar una maniobra SHALL NOT borrar sus
puntuaciones: queda deshabilitada y, si se vuelve a declarar, vuelve a mostrarse con las puntuaciones que
tenía.

Las maniobras declaradas de un deporte que el deportista deja de practicar en la misma petición SHALL NOT
modificarse: conservan su estado, dejan de mostrarse en el perfil y vuelven a la vista si el deporte se
retoma. La API SHALL rechazar con `400 Bad Request` una maniobra que no exista en el catálogo y una maniobra
que no pertenezca a ninguno de los deportes que el deportista practica tras la petición, sin cambiar ninguna
maniobra cuando rechaza.

#### Scenario: Deportista declara una maniobra
- **WHEN** un deportista con perfil envía el conjunto de maniobras con una que no tenía declarada
- **THEN** la API responde `200`, la maniobra queda declarada y aparece en su perfil

#### Scenario: Deportista retira una maniobra
- **WHEN** un deportista envía el conjunto de maniobras sin una que tenía habilitada
- **THEN** la API responde `200`, la maniobra deja de aparecer en su perfil y conserva sus puntuaciones

#### Scenario: Deportista vuelve a declarar una maniobra retirada
- **WHEN** el deportista envía de nuevo una maniobra que había retirado
- **THEN** la maniobra vuelve a aparecer en su perfil con las puntuaciones que tenía

#### Scenario: Maniobra desconocida
- **WHEN** el deportista envía un identificador que no corresponde a ninguna maniobra del catálogo
- **THEN** la API responde `400` y no cambia ninguna maniobra

#### Scenario: Maniobra de un deporte que no practica
- **WHEN** el deportista envía una maniobra de un deporte que no está entre los que practica tras la petición
- **THEN** la API responde `400` y no cambia ninguna maniobra

#### Scenario: Deja de practicar un deporte con maniobras declaradas
- **WHEN** el deportista retira un deporte del conjunto de deportes practicados sin mencionar sus maniobras
- **THEN** las maniobras de ese deporte conservan su estado, dejan de mostrarse en el perfil y vuelven a mostrarse si el deporte se vuelve a practicar
