# Tasks

## 1. Portada

- [x] 1.1 Quitar de `Pages/Home.razor` el bloque de cifras del hero (`200`/`204`/`401`), la tarjeta de estados del endpoint y la tarjeta de configuración del cliente con su lista de pasos. Verificación: `dotnet build src/HSoft.SocialSchool.Web/HSoft.SocialSchool.Web.csproj` sin errores y `/` no muestra códigos de estado ni claves de configuración.
- [x] 1.2 Convertir la tarjeta de sesión en «Tu cuenta»: nombre, correo, tipo de cuenta y estado con etiquetas legibles; fuera `userType`, su valor crudo y el `sub`, y los ayudantes que solo la alimentaban. Verificación: la portada muestra esos cuatro datos y compila sin miembros sin uso.
- [x] 1.3 Actualizar en `README-frontend.md` la fila de `/` de la tabla de páginas, que hoy anuncia estados del endpoint y configuración. Verificación: la descripción de `/` no menciona endpoints ni códigos.

## 2. Perfil

- [x] 2.1 Quitar de `Pages/Profile/MyProfile.razor` el chip del endpoint con su estado, el subtítulo técnico y el aviso que explica el contrato, junto con `ApiStatusText` y `ApiStatusTone`. Verificación: `/profile` no muestra la ruta ni códigos y el proyecto compila.
- [x] 2.2 Reescribir en lenguaje de usuario el bloque de cuenta sin perfil y el mensaje de perfil creado, y sustituir la lista de claims por el resumen de la cuenta (tipo, estado, correo). Verificación: los dos estados se explican sin `204`, `200` ni nombres de claims.
- [x] 2.3 Actualizar en `README-frontend.md` la fila de `/profile`, que hoy se describe como «200/204/401». Verificación: la fila describe la pantalla, no los códigos.

## 3. Layout y navegación

- [x] 3.1 Quitar de `Components/Layout/MainLayout.razor` el `userType «…»` que aparece bajo el nombre, el bloque «Autenticación OIDC» con la frase del bearer y la nota del token del panel lateral. Se quedan nombre, etiqueta del tipo de cuenta, avatar y cerrar sesión. Verificación: la cabecera no muestra valores del token y compila sin miembros huérfanos.

## 4. Resto de pantallas

- [x] 4.1 Quitar la etiqueta «Datos del API» de `FriendsPage`, la frase «los filtros se resuelven en memoria» del subtítulo de `SchoolsPage` y la promesa de endpoint de `SchoolDetailPage`. Verificación: ninguna de las tres pantallas nombra el servicio ni su forma de resolver los datos.
- [x] 4.2 Cambiar en `AthleteProfileForm`, `SchoolProfileForm` y `ProfileView` las menciones a «204 No Content» y a la nota del contrato por instrucciones de usuario. Verificación: un `findstr` de `204` en `Components` no devuelve nada.

## 5. Estilos

- [x] 5.1 Retirar de `wwwroot/css/app.css` las clases que quedan sin uso tras los recortes. Verificación: cada clase retirada tenía cero usos y el cliente compila. Corrección sobre el enunciado inicial: los estados vacíos usan `.empty-*`, así que `state-code`, `state-code-inline`, `state-list`, `state-line`, `state-line strong`, `state-line p`, `small-heading`, `check-list`, `check-list li`, `check-list .icon`, `mono` y `.topbar-user-text span` también quedaron sin uso y se retiraron; `state-banner` se queda porque lo usa `MyProfile`.

## 6. Verificación de conjunto

- [x] 6.1 Barrido de texto sobre `src/HSoft.SocialSchool.Web/**/*.razor` con `findstr` de `/api/`, `200`, `204`, `401`, `userType`, `bearer`: las únicas coincidencias admitidas son el aviso de configuración de `App.razor` y la página de acceso. Verificación: el barrido no devuelve ninguna otra línea. Resultado real: cero coincidencias en todo el proyecto.
- [ ] 6.2 Compilar la solución y recorrer a mano las cinco rutas (`/`, `/profile`, `/friends`, `/schools`, `/schools/{id}`) con sesión, comprobando que se leen como producto y que ningún estado vacío o de error ha cambiado de texto. Verificación: `dotnet build HSoft.SocialSchool.slnx` sin errores nuevos y ninguna pantalla muestra rutas, códigos ni claims.
