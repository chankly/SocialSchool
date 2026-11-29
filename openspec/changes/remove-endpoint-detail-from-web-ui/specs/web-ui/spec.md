# Spec Delta

## Purpose

Fija qué información puede ver el usuario en la interfaz del cliente web y en qué vocabulario: producto
y datos propios, nunca la fontanería del servicio que hay detrás.

## ADDED Requirements

### Requirement: La interfaz no muestra detalles de implementación

Las pantallas de la aplicación SHALL NOT mostrar rutas de servicio, verbos HTTP, códigos de estado,
nombres de claims del token ni sus valores en crudo, ni los valores de configuración del cliente (URL del
API, autoridad de identidad, identificador del cliente). SHALL NOT explicar el contrato del servicio ni
cómo se resuelven internamente los datos.

#### Scenario: Perfil propio

- **WHEN** un usuario autenticado abre su perfil
- **THEN** ve sus datos, sin la ruta del servicio, el verbo ni el código de estado de la consulta

#### Scenario: Portada

- **WHEN** un usuario autenticado abre la portada
- **THEN** no ve estados del servicio, ni nombres de claims, ni los valores con los que está configurado el cliente

#### Scenario: Pantalla nueva

- **WHEN** se añade una pantalla al cliente
- **THEN** no incluye rutas, verbos ni códigos salvo que formen parte del contenido del producto

### Requirement: La cuenta se describe en vocabulario de producto

El tipo de cuenta y su estado SHALL mostrarse con etiquetas comprensibles para el usuario. SHALL NOT
mostrarse el valor que trae el token ni el nombre técnico del claim.

#### Scenario: Deportista

- **WHEN** la cuenta es de tipo deportista
- **THEN** la interfaz lo llama «Deportista» y no muestra el valor del token que lo indica

#### Scenario: Escuela pendiente de validación

- **WHEN** la cuenta es una escuela que todavía no ha sido validada
- **THEN** la interfaz lo indica como «Pendiente de validación» y no con un estado interno

### Requirement: El aviso de configuración es la única excepción

Cuando al cliente le falta configuración para funcionar, la interfaz SHALL indicar qué claves faltan,
porque es el único diagnóstico disponible para quien lo despliega. Con la configuración completa SHALL
NOT mostrarse ese aviso ni las claves en ninguna pantalla.

#### Scenario: Cliente sin configurar

- **WHEN** alguien abre el cliente sin los valores necesarios
- **THEN** ve el aviso con las claves que faltan y ninguna pantalla de datos

#### Scenario: Cliente configurado

- **WHEN** el cliente tiene la configuración completa
- **THEN** no aparece el aviso ni se ven las claves en ninguna pantalla

### Requirement: Los mensajes de estado hablan de la situación

Los estados vacíos y los errores SHALL describir la situación y lo que puede hacer el usuario, sin
códigos ni rutas.

#### Scenario: Fallo al cargar

- **WHEN** una pantalla no consigue cargar sus datos
- **THEN** explica qué ha pasado en lenguaje llano y ofrece reintentar, sin mencionar el servicio ni el código de error

#### Scenario: Lista vacía

- **WHEN** una lista no tiene elementos
- **THEN** explica por qué puede estar vacía en lugar de dejar el hueco
