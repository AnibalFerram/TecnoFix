# TecnoFix

Sistema web para la gestión de un servicio técnico de reparación de equipos. Permite seguir cada orden de reparación desde que el equipo se recibe hasta que se entrega al cliente, con el cliente informado en cada etapa.

## Funcionalidades

**Cliente**
- Se registra en el sistema y recibe una contraseña temporal por correo.
- Consulta el seguimiento de sus órdenes con una línea de tiempo de estados.
- Aprueba o rechaza el presupuesto desde su cuenta.
- Recibe un correo con el reporte PDF de su orden cuando el equipo queda listo para retiro.

**Técnico**
- Registra órdenes de reparación, cada una con un número único.
- Registra el diagnóstico y el presupuesto (mano de obra y repuestos).
- Registra avances de la reparación, filtra las órdenes por estado y marca las órdenes como listas para retiro.
- Registra la entrega del equipo, incluso cuando el presupuesto fue rechazado.

**Administrador**
- Registra técnicos, que reciben una contraseña temporal por correo.
- Gestiona el catálogo de tipos de equipo y especialidades.
- Consulta estadísticas de las órdenes por rango de fechas y las exporta a PDF.

**Todos los usuarios** inician sesión con su rol y pueden cambiar su contraseña. Cada cambio de estado queda registrado en una bitácora y toda operación que modifica datos pide confirmación.

## Arquitectura

```
Navegador ──> Frontend React (Vercel)
    │
    └──── HTTPS /api ──> API ASP.NET Core (Render) ──> PostgreSQL (Neon)
                                  └──> SendGrid (correos)
```

El backend está organizado en controladores, servicios, DTO y modelos de Entity Framework Core. Cada servicio tiene una sola responsabilidad; por ejemplo, la actualización de estado, el aviso por correo y la generación del reporte PDF de una orden están en clases separadas.

## Tecnologías

### Backend
- .NET 10 y ASP.NET Core Web API
- Entity Framework Core 10.0.12 con Npgsql 10.0.3 (PostgreSQL)
- Autenticación con JWT en cookie y contraseñas con BCrypt.Net-Next 4.2.0
- QuestPDF 2026.9.2 para los reportes PDF
- SendGrid 9.29.3 para los correos

### Frontend
- React 18.3.1 con TypeScript 5.6.2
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

| Parte | Servicio |
|---|---|
| Frontend | Vercel |
| Backend | Render (contenedor Docker) |
| Base de datos | PostgreSQL en Neon |
| Correo | SendGrid |

Versión desplegada: [https://tecno-fix-ochre.vercel.app/](https://tecno-fix-ochre.vercel.app/)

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

## Contexto

Proyecto desarrollado en equipo (4 integrantes) para el curso Ingeniería de Software de la Universidad Católica del Norte, en 2026, en tres iteraciones con un cliente. Este repositorio es mi copia personal del proyecto, con ajustes posteriores para su presentación.
