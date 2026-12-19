# TecnoFix

## Descripción

TecnoFix es una aplicación web para la gestión de un servicio técnico. Cubre el ciclo completo de una orden de reparación: el técnico la registra, hace el diagnóstico y el presupuesto, el cliente lo aprueba o rechaza desde su cuenta, el técnico registra los avances, el cliente recibe un correo con un reporte PDF cuando su equipo queda listo para retiro y, finalmente, se registra la entrega. El administrador gestiona técnicos, tipos de equipo y estadísticas de las órdenes.

## Contexto del proyecto

Proyecto del curso **Ingeniería de Software** (Universidad Católica del Norte, segundo semestre 2026), desarrollado por el equipo **AuraTech SoftCoders** (4 integrantes) en **tres iteraciones** con un cliente del curso, que aprobaba por correo los requerimientos de cada iteración.

| Integrante | Rol |
|---|---|
| Aníbal Fernández | Líder de equipo |
| Javiera Barreda | Líder de calidad |
| Daniela Ríos | Encargada del despliegue |
| Matías Sanabria | Líder de programación |

La versión entregada en el curso es el tag `v1.0.0`. Esta copia incluye además las mejoras posteriores descritas al final de este documento.

### Mi aporte (Aníbal Fernández)

- **Registro de técnicos:** el administrador crea la cuenta del técnico y el sistema le envía por correo una contraseña temporal.
- **Registro de órdenes de reparación:** el técnico registra el equipo, la falla reportada y los accesorios, y la orden recibe un número único.
- **Actualización del estado de las órdenes:** el técnico registra avances con comentario obligatorio en las órdenes en reparación, las filtra por estado y las pasa a *Lista para retiro*. En ese momento el cliente recibe un correo con el reporte PDF de su orden.
- **Cambio de diseño (cohesión):** al principio, `OrderStatusService` cambiaba el estado, armaba y enviaba el correo y generaba el PDF. Para cambiar el texto del correo había que modificar el servicio de estados, con el riesgo de romper la lógica de estados. Se separó en tres clases con una sola responsabilidad cada una: `OrderStatusService` (estados y bitácora), `OrderNotificationService` (correo al cliente) y `OrderReportService` (datos del PDF). Commit `f7e447e`.

## Tecnologías utilizadas

### Backend
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10.0.12
- PostgreSQL mediante Neon
- Npgsql Entity Framework Core 10.0.3
- JWT para autenticación
- BCrypt.Net-Next 4.2.0
- QuestPDF 2026.9.2
- SendGrid 9.29.3

### Frontend
- React 18.3.1
- TypeScript 5.6.2
- Vite 6.4.6
- React Router 7.18.4
- SweetAlert2 11.26.25

## Requisitos previos

Para ejecutar el proyecto localmente se necesita:

- .NET SDK 10.
- Node.js y npm.
- Acceso a una base de datos PostgreSQL en Neon.
- Credenciales de configuración para los servicios externos utilizados por el backend.

## Instalación y ejecución local

### 1. Clonar el repositorio

```bash
git clone https://github.com/AnibalFerram/TecnoFix.git
cd TecnoFix
```

### 2. Configurar el backend

Ubicarse en la carpeta `backend`:

```bash
cd backend
```

Crear el archivo `appsettings.Local.json` en esta carpeta. Este archivo permite configurar los valores locales sin incorporarlos al repositorio.

Utilizar la siguiente estructura:

```json
{
  "ConnectionStrings": {
    "TecnoFixConnection": "<CADENA_DE_CONEXION_NEON_DESARROLLO>"
  },
  "UrlFront": "http://localhost:5173",
  "Jwt": {
    "Issuer": "<JWT_ISSUER>",
    "Audience": "<JWT_AUDIENCE>",
    "SecretKey": "<JWT_SECRET_KEY>"
  },
  "SendGrid": {
    "ApiKey": "<SENDGRID_API_KEY>",
    "FromEmail": "<CORREO_REMITENTE>",
    "FromName": "<NOMBRE_REMITENTE>"
  }
}
```

Reemplazar los valores de ejemplo por la configuración correspondiente al entorno de desarrollo. No utilizar credenciales de producción ni compartir este archivo.

Restaurar las dependencias y ejecutar el backend:

```bash
dotnet restore
dotnet run
```

El backend estará disponible localmente en:

`http://localhost:5174`

Las migraciones de Entity Framework Core y los datos iniciales se aplican automáticamente al iniciar la aplicación.

### 3. Configurar el frontend

Abrir una terminal en la carpeta `frontend`:

```bash
cd frontend
```

Crear el archivo `.env.local` con la siguiente variable:

```env
VITE_API_URL=http://localhost:5174/api
```

Instalar las dependencias:

```bash
npm install
```

Iniciar el servidor de desarrollo:

```bash
npm run dev
```

El frontend estará disponible en:

`http://localhost:5173`

## Variables de entorno y configuración

| Variable o clave | Descripción |
|---|---|
| `ConnectionStrings__TecnoFixConnection` | Cadena de conexión a PostgreSQL en Neon. |
| `UrlFront` | Dirección del frontend autorizada por CORS. |
| `Jwt__Issuer` | Emisor del token JWT. |
| `Jwt__Audience` | Audiencia del token JWT. |
| `Jwt__SecretKey` | Clave secreta utilizada para firmar los tokens. |
| `SendGrid__ApiKey` | Clave de acceso a SendGrid. |
| `SendGrid__FromEmail` | Correo remitente. |
| `SendGrid__FromName` | Nombre del remitente. |
| `VITE_API_URL` | Dirección base de la API utilizada por el frontend. |

Los valores reales deben mantenerse fuera del repositorio. Para el entorno local se utilizan los archivos `appsettings.Local.json` y `.env.local`, que no deben ser publicados.

## Despliegue

- **URL:** [https://tecno-fix-ochre.vercel.app/](https://tecno-fix-ochre.vercel.app/)
- **Base de datos:** PostgreSQL alojado en Neon.

## Usuarios de prueba

Las siguientes cuentas están destinadas a realizar pruebas funcionales en el entorno de desarrollo:

| Rol | Correo electrónico | Contraseña |
|---|---|---|
| Administrador | `admin@tecnofix.cl` | `Admin123` |
| Técnico | `TecnicoPrueba@tecnofix.cl` | `Tecnico123` |
| Cliente | `ClientePrueba@tecnofix.cl` | `Cliente123` |

Estas credenciales son exclusivamente para pruebas. No deben utilizarse como credenciales de producción.

## Estándar de programación

Para conocer las convenciones de desarrollo, arquitectura, nomenclatura, documentación y gestión del código fuente, consultar el documento:

[Estándar de programación y arquitectura (NF04)](docs/ESTANDAR_PROGRAMACION.md)

## Mejoras posteriores al curso (v1.1.0)

Respuesta a los hallazgos que el cliente detectó en la demostración final:

- **Registrar entrega:** el cliente observó que el límite de 150 caracteres del nombre de quien retira no estaba en la ERS ni se había acordado con él. Como el curso terminó, decidí mantenerlo como decisión técnica propia: coincide con el largo de la columna en la base de datos y cubre cualquier nombre completo. En un proyecto con cliente, esta regla se acordaría por correo antes de implementarla.
- **Reporte PDF:** el total del presupuesto quedó alineado con los demás montos.
- **Correo de Lista para retiro:** ahora incluye el logo de TecnoFix, publicado junto al frontend (`frontend/public/logo.png`) y tomado de la dirección configurada en `UrlFront`.
