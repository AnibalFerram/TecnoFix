# Estándar de programación y arquitectura — TecnoFix

## 1. Introducción

Este documento establece las convenciones de arquitectura, organización del código, nomenclatura, documentación y control de versiones utilizadas durante el desarrollo de TecnoFix.

Su propósito es mantener una estructura consistente, facilitar la comprensión del código y permitir que los cambios realizados por los integrantes del equipo puedan integrarse y mantenerse de forma ordenada.

Estas convenciones se establecen en concordancia con el requisito no funcional NF04 de la Especificación de Requisitos de Software (ERS).

## 2. Arquitectura general del sistema

TecnoFix utiliza una arquitectura cliente-servidor, separada en dos aplicaciones:

- **Frontend:** aplicación web desarrollada con React y TypeScript. Presenta la interfaz al usuario, administra la navegación y el estado de la sesión, y realiza solicitudes a la API.
- **Backend:** API REST desarrollada con ASP.NET Core Web API. Recibe las solicitudes HTTP, aplica las validaciones y reglas de negocio, coordina los servicios y accede a la base de datos.
- **Base de datos:** PostgreSQL, administrada desde el backend mediante Entity Framework Core y el proveedor Npgsql.

La comunicación entre el frontend y el backend se realiza mediante solicitudes HTTP a los endpoints de la API. La autenticación utiliza tokens JWT transportados mediante una cookie de autenticación.

### 2.1 Organización del backend

El backend se organiza en componentes con responsabilidades diferenciadas:

| Directorio | Responsabilidad |
|---|---|
| `Controller` | Contiene los controladores de la API. Reciben las solicitudes HTTP, obtienen los parámetros de entrada, aplican las validaciones correspondientes al endpoint y coordinan la respuesta mediante los servicios. |
| `Services` | Contiene la lógica de negocio y la implementación de los casos de uso. Los servicios realizan las operaciones necesarias y coordinan el acceso a los datos. |
| `Services/Interfaces` | Define los contratos de los servicios, permitiendo que los controladores dependan de abstracciones y no de sus implementaciones concretas. |
| `DTO` | Contiene los objetos utilizados para recibir datos desde las solicitudes y entregar información mediante las respuestas de la API. |
| `Model` | Contiene las entidades y tipos principales del dominio del sistema. |
| `Data` | Contiene el contexto de Entity Framework Core y los componentes relacionados con la inicialización de datos. |
| `Utils` | Agrupa utilidades y operaciones reutilizables que apoyan distintos componentes del sistema. |
| `Pdf` | Contiene los componentes destinados a la construcción y presentación de documentos PDF. |

El backend utiliza controladores de ASP.NET Core (`ControllerBase`) para exponer endpoints REST. Por ello, la organización se basa en el modelo de controladores de ASP.NET Core para API, sin utilizar vistas MVC tradicionales: la interfaz de usuario se encuentra implementada de manera independiente en el frontend.

Los servicios se registran mediante inyección de dependencias en el inicio de la aplicación. Cuando existe una interfaz para un servicio, los controladores reciben ese contrato como dependencia.

### 2.2 Organización del frontend

El frontend se organiza dentro de `frontend/src`:

| Directorio | Responsabilidad |
|---|---|
| `Api` | Contiene los módulos encargados de comunicarse con los endpoints del backend. |
| `Components` | Contiene componentes reutilizables de interfaz. |
| `Context` | Contiene contextos de React utilizados para compartir estado entre componentes, como el contexto de autenticación. |
| `Page` | Agrupa las páginas o vistas correspondientes a las distintas funcionalidades del sistema. |
| `Types` | Define los tipos e interfaces de TypeScript utilizados por la aplicación. |
| `Utils` | Contiene funciones y utilidades compartidas. |
| `assets` | Contiene recursos estáticos utilizados por la interfaz. |

La aplicación utiliza React Router DOM para la navegación entre páginas. Los módulos de `Api` centralizan las solicitudes al backend, mientras que las páginas y componentes presentan la información y permiten la interacción del usuario.

### 2.3 Flujo general de una solicitud

De manera general, una operación sigue este flujo:

1. El usuario realiza una acción desde una página o componente del frontend.
2. El módulo correspondiente de `Api` envía la solicitud HTTP al backend.
3. El controlador recibe la solicitud y valida los parámetros de entrada que correspondan.
4. El controlador invoca el servicio responsable del caso de uso.
5. El servicio ejecuta la lógica de negocio y accede a los datos mediante el contexto de Entity Framework Core cuando es necesario.
6. El backend devuelve una respuesta HTTP y el frontend actualiza la interfaz según el resultado.

## 3. Tecnologías principales

Las tecnologías utilizadas por el proyecto se organizan de la siguiente manera:

### Backend

- .NET 10 y ASP.NET Core Web API.
- Entity Framework Core para el acceso y mapeo de datos.
- PostgreSQL como sistema de gestión de base de datos.
- Npgsql como proveedor de Entity Framework Core para PostgreSQL.
- JWT para autenticación.
- BCrypt.Net-Next para el manejo seguro de contraseñas.
- SendGrid para el envío de correos electrónicos.
- QuestPDF para la generación de documentos PDF.
- Swashbuckle para la documentación de la API mediante Swagger.

### Frontend

- React.
- TypeScript.
- Vite como herramienta de desarrollo y construcción.
- React Router DOM para la navegación.
- React Datepicker para la selección de fechas.
- React Icons para iconografía.
- SweetAlert2 para alertas y cuadros de diálogo.
- ESLint para análisis estático y consistencia del código.

Las versiones exactas de las dependencias se mantienen declaradas en `backend/backend.csproj` y `frontend/package.json`, junto con el archivo de bloqueo de dependencias del frontend (`frontend/package-lock.json`).

## 4. Convenciones de nomenclatura

Los identificadores utilizados en el código deben escribirse en inglés para mantener una nomenclatura uniforme en todo el proyecto.

Se utilizan las siguientes convenciones:

| Elemento | Convención | Ejemplo |
|---|---|---|
| Clases y tipos | PascalCase | `UserService` |
| Métodos y funciones | PascalCase | `GetUserById()` |
| Variables | camelCase | `userName` |
| Parámetros | camelCase | `userId` |
| Constantes | UPPER_SNAKE_CASE | `MAX_LOGIN_ATTEMPTS` |
| Interfaces de C# | Prefijo `I` y PascalCase | `IAuthService` |

Los nombres deben ser descriptivos y representar la responsabilidad o el dato que identifican. Se deben evitar abreviaturas poco claras y nombres que no permitan comprender el propósito del elemento.

## 5. Idioma y documentación del código

Se establece una separación entre el idioma de los identificadores y el idioma de la documentación:

- Los nombres de clases, métodos, variables, parámetros y demás identificadores del código deben estar en inglés.
- Los comentarios y la documentación XML del código deben estar en español.
- La documentación general del proyecto debe estar en español.
- Los textos visibles para el usuario deben estar en español.
- Los mensajes definidos por los requisitos del sistema deben conservar su significado y contenido.

Los comentarios deben aportar información útil sobre el propósito, las reglas o las decisiones que no resulten evidentes al leer el código. Se debe evitar agregar comentarios que solamente repitan lo que ya expresa una instrucción.

## 6. Organización de commits

Los commits deben utilizar el siguiente formato:

`tipo(scope): descripción breve en español`

Cuando corresponda, se puede incorporar el requisito relacionado en la descripción.

El cuerpo del commit debe explicar con mayor detalle los cambios realizados, su propósito y las consideraciones relevantes.

### 6.1 Tipos de commit

| Tipo | Uso |
|---|---|
| `feat` | Incorporación de una nueva funcionalidad. |
| `fix` | Corrección de un error. |
| `refactor` | Modificación de la estructura interna del código sin alterar el comportamiento esperado. |
| `docs` | Cambios en documentación. |
| `test` | Incorporación o modificación de pruebas. |
| `chore` | Tareas de mantenimiento o auxiliares. |
| `build` | Cambios relacionados con compilación, dependencias o configuración de construcción. |

### 6.2 Scopes

El `scope` identifica el área del proyecto afectada por el cambio. Entre los scopes utilizados se encuentran:

- `auth`
- `backend`
- `frontend`
- `repo`
- `readme`
- `deploy`
- `database`
- `orders`
- `users`

El scope debe ser breve y representar de manera clara el componente o funcionalidad modificada.

### 6.3 Ejemplos

```text
feat(auth): agregar recuperación de contraseña
fix(orders): corregir validación de órdenes
refactor(usu-004): centralizar la política de contraseñas
docs(readme): actualizar documentación del proyecto
```

## 7. Convención de nombres de ramas

Las ramas deben utilizar nombres en inglés, escritos en minúsculas y separados por guiones cuando corresponda.

Se utiliza el formato:

`tipo/descripcion-breve`

### 7.1 Tipos de ramas

| Prefijo | Uso |
|---|---|
| `feature/` | Desarrollo de nuevas funcionalidades. |
| `fix/` | Corrección de errores. |
| `refactor/` | Modificaciones estructurales del código. |
| `docs/` | Cambios en documentación. |
| `chore/` | Mantenimiento y tareas auxiliares. |

### 7.2 Ejemplos

```text
feature/password-recovery
fix/order-validation
refactor/auth-service
docs/update-readme
chore/update-dependencies
```

### 7.3 Ramas principales

- `main`: rama principal del proyecto. Contiene la versión estable del sistema.

Las nuevas funcionalidades, refactorizaciones y correcciones deben desarrollarse en ramas independientes y posteriormente integrarse mediante Pull Requests.

## 8. Pull Requests y revisión de cambios

Los cambios destinados a integrarse en la rama principal deben realizarse mediante un Pull Request.

Antes de solicitar su revisión, el responsable del cambio debe verificar que:

- El código respeta las convenciones de nomenclatura.
- Los identificadores están escritos en inglés.
- Los comentarios y la documentación respetan el idioma definido.
- Los commits utilizan el formato establecido.
- La rama utiliza la convención de nombres correspondiente.
- El cambio mantiene la organización y responsabilidades de los componentes.
- Se han realizado las comprobaciones necesarias para evitar errores evidentes o regresiones.

La revisión de estándares no reemplaza la revisión técnica y funcional del cambio. Ambas deben considerarse antes de integrar las modificaciones.

### Responsable de revisión de estándares

**Matías Sanabria García.**

Es responsable de revisar el cumplimiento de las convenciones de código, documentación, nomenclatura y commits en los Pull Requests.

## 9. Mantenimiento del estándar

Todos los integrantes del equipo deben respetar las convenciones establecidas y mantener actualizada la documentación cuando se introduzcan cambios relevantes en la arquitectura, organización o procedimientos de desarrollo.

Cualquier modificación a estas convenciones debe ser revisada y acordada por el equipo. Una vez aprobada, debe actualizarse este documento para que continúe representando las prácticas vigentes del proyecto.
