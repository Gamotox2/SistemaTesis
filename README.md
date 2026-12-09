# SistemaTesis

Sistema web institucional para la gestión integral de **resoluciones académicas, tesis, tesistas, asesores y jurados evaluadores** de la Escuela Profesional de Ingeniería Informática (Universidad Nacional de Trujillo).

Permite centralizar el historial documental de resoluciones directorales y de decanato, controlar la trazabilidad de sustentaciones y generar reportes ejecutivos con exportación compatible con herramientas ofimáticas.

---

## Características principales

- **Panel ejecutivo (Dashboard):** Indicadores en tiempo real de resoluciones registradas, tesis sustentadas, pendientes, emisiones del año lectivo, plana docente y actividad reciente.
- **Búsqueda y filtros combinados:** Filtrado por número de resolución, título de tesis, estudiante o docente, año de emisión, tipo de trámite y estado de sustentación, con búsqueda insensible a tildes y mayúsculas mediante la extensión `unaccent` de PostgreSQL.
- **Registro y edición sincronizada:** Autocompletado de tesis existentes, vinculación bidireccional entre resoluciones de nombramiento de asesor y de jurado, y soporte de la regla histórica **Vocal = Asesor** para resoluciones anteriores a 2024.
- **Validación integral:** Validación visual en cliente y validación transaccional en servidor (campos obligatorios, coherencia entre fecha de emisión y sustentación, y prevención de duplicados).
- **Reportes y trazabilidad:** Reportes por docente y cargo (`Asesor`, `Presidente`, `Secretario`, `Vocal`), consulta de línea de tiempo histórica por estudiante y exportación a **CSV con codificación UTF-8 BOM** (delimitador `;`).
- **Autenticación y control de acceso:** Inicio de sesión con cookies `HttpOnly`, almacenamiento de contraseñas con hash PBKDF2 (`PasswordHasher`) y autorización basada en roles (`Admin` y `Consulta`).

---

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| **Backend / Framework** | C#, .NET 10 (`net10.0`), ASP.NET Core MVC |
| **ORM y acceso a datos** | Entity Framework Core 10.0.12, `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.3, `EFCore.NamingConventions` 10.0.1 |
| **Base de datos** | PostgreSQL (`repositorio_db`) con extensión `unaccent` |
| **Frontend** | Razor Views, HTML5, CSS3, Bootstrap 5, JavaScript / jQuery Validation |
| **Seguridad** | ASP.NET Core Cookie Authentication, `PasswordHasher<Usuario>` (PBKDF2), protección CSRF (`ValidateAntiForgeryToken`) |

---

## Vistas principales

### Dashboard ejecutivo
![Dashboard ejecutivo del SistemaTesis](./docs/capturas/02_dashboard_admin.png)

### Búsqueda y filtrado de resoluciones
![Vista de búsqueda con filtros del SistemaTesis](./docs/capturas/preview_busqueda.png)

### Formulario de registro con validación visual
![Formulario de registro mostrando validación visual](./docs/capturas/07_validacion_visual.png)

---

## Arquitectura del proyecto

```text
SistemaTesis/
├── Controllers/       # Controladores MVC (Home, Cuenta, Documentos, Reportes, ConsultaAlumno)
├── Data/              # DbContext de Entity Framework Core (ApplicationDbContext) y mapeo snake_case
├── Models/            # Entidades de dominio, DTOs y ViewModels
├── Services/          # Capa de servicios de negocio y utilitarios (TesisService, NumeroResolucionHelper)
├── Views/             # Vistas Razor organizadas por controlador y parciales compartidas
├── Scripts/           # Scripts SQL idempotentes de esquema y columnas adicionales
├── wwwroot/           # Recursos estáticos (CSS, JS, imágenes y librerías frontend)
├── docs/              # Manual de usuario, informe de pruebas y capturas de pantalla
├── Program.cs         # Configuración de servicios, middleware, autenticación y seeder inicial
└── appsettings.json   # Configuración base y plantilla de cadena de conexión
```

---

## Ejecución local

### Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/) (con la extensión `unaccent` habilitada en la base de datos)

### 1. Clonar el repositorio

```bash
git clone <URL_DEL_REPOSITORIO>
cd SistemaTesis
```

### 2. Preparar la base de datos PostgreSQL

Crea la base de datos `repositorio_db` y habilita la extensión `unaccent`:

```sql
CREATE DATABASE repositorio_db;
\c repositorio_db
CREATE EXTENSION IF NOT EXISTS unaccent;
```

Ejecuta los scripts SQL disponibles en `Scripts/` sobre `repositorio_db` (por ejemplo, `Scripts/crear_tabla_usuario.sql` y `Scripts/agregar_columnas_sustentacion.sql`, según el estado inicial de tu esquema).

### 3. Configurar la cadena de conexión

Se recomienda utilizar **User Secrets** en desarrollo para no exponer credenciales en el repositorio:

```bash
dotnet user-secrets set "ConnectionStrings:PostgresConnection" "Host=localhost;Port=5432;Database=repositorio_db;Username=postgres;Password=TU_PASSWORD"
```

O bien configurar `ConnectionStrings:PostgresConnection` en `appsettings.json` / variables de entorno.

### 4. Credenciales iniciales de demostración

Si la tabla `usuario` está vacía al arrancar la aplicación, el seeder en `Program.cs` crea dos cuentas de demostración (configurables mediante la sección `SeedUsers` en configuración o variables de entorno):

- **Admin (lectura y escritura):** `admin@ejemplo.edu` / `AdminDemo2026!`
- **Consulta (solo lectura):** `consulta@ejemplo.edu` / `ConsultaDemo2026!`

> Puedes personalizar estos valores antes del primer arranque definiendo `SeedUsers:AdminEmail`, `SeedUsers:AdminPassword`, `SeedUsers:ConsultaEmail` y `SeedUsers:ConsultaPassword` en User Secrets o variables de entorno.

### 5. Compilar y ejecutar

```bash
dotnet restore
dotnet run --launch-profile http
```

La aplicación quedará disponible en `http://localhost:5165` (o `https://localhost:7141` con el perfil `https`).

---

## Documentación adicional

- [Manual de Usuario del SistemaTesis](./docs/Manual_Usuario_SistemaTesis.md)
- [Informe de Pruebas Funcionales del SistemaTesis](./docs/Informe_Pruebas_SistemaTesis.md)
