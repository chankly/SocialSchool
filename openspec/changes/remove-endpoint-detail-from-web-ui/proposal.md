# Proposal

## Why

Las pantallas siguen documentando la implementación: rutas de endpoint, verbos, códigos de estado, el
claim `userType`, el `sub` del token y hasta la configuración del cliente. Nacieron así para revisar el
contrato mientras se construía la web, pero ahora que la aplicación es funcional le enseñan al usuario
la fontanería en lugar del producto.

## What Changes

- Fuera de todas las pantallas los detalles de implementación: rutas (`/api/...`), verbos, códigos de
  estado (`200`, `204`, `401`), nombres y valores crudos de claims (`userType`, `sub`), valores de
  configuración (API, Keycloak, clientId) y las notas que explican el contrato o la estrategia de
  filtrado.
- El tipo de cuenta y el estado se quedan, pero como vocabulario de producto («Deportista», «Escuela»,
  «Pendiente de validación»), no como claims del token.
- La portada deja de ser un panel de diagnóstico: mantiene saludo, hero, pilares, el resumen de la
  cuenta y la comunidad.
- Se conservan sin cambios los estados vacíos, los mensajes de error y el aviso de configuración
  incompleta, que es la única excepción: nombra las claves que faltan porque es el único diagnóstico
  que tiene quien despliega el cliente.
- Se retiran los miembros y estilos que quedan sin uso al quitar esos bloques.

## Capabilities

### New Capabilities

- `web-ui`: qué información puede ver el usuario en la interfaz y en qué vocabulario, con el aviso de
  configuración como excepción explícita.

### Modified Capabilities

- Ninguna. El cambio no altera comportamiento de negocio ni de acceso; cambia qué se pinta.

## Impact

- **Cliente web** (`src/HSoft.SocialSchool.Web`): `Pages/Home.razor`, `Pages/Profile/MyProfile.razor`,
  `Components/Layout/MainLayout.razor`, `Pages/Friends/FriendsPage.razor`,
  `Pages/Schools/SchoolsPage.razor`, `Pages/Schools/SchoolDetailPage.razor`,
  `Components/Profile/AthleteProfileForm.razor`, `Components/Profile/SchoolProfileForm.razor`,
  `Components/Profile/ProfileView.razor` y las clases muertas de `wwwroot/css/app.css`.
- **Sin cambios** en el API, en `Domain`/`Application`/`Persistence`, en la configuración de Keycloak,
  en `App.razor` ni en las rutas de acceso.
- **Documentación**: `README-frontend.md` deja de citar la portada como escaparate del contrato.
- **Verificación**: no hay tests de interfaz; se comprueba compilando y con un barrido de texto sobre
  los `.razor` que solo debe encontrar las menciones del aviso de configuración.
