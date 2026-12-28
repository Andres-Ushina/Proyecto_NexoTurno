# NexoTurno

Plataforma web para la gestión multitenant de reservas y establecimientos.

## Requisitos

- .NET 10 (la solución apunta a `net10.0`; el equipo de desarrollo tiene SDK 11.0.101 y runtime 10.0.13).
- PostgreSQL 18.
- Git.
- EF Core y Npgsql 10; sus paquetes están referenciados en los proyectos correspondientes.

## Estructura

- `NexoTurno.Web`: interfaz ASP.NET Core MVC y punto de entrada web.
- `NexoTurno.Application`: casos de uso y coordinación de la aplicación.
- `NexoTurno.Domain`: modelo y reglas de negocio.
- `NexoTurno.Infrastructure`: adaptadores de persistencia e integraciones.
- `tests`: reservado para proyectos de pruebas posteriores.

## Base de datos local

La base `nexoturno` debe existir en PostgreSQL. La cadena de conexión se guarda en User Secrets, fuera del repositorio. Desde esta carpeta, ejecuta el ayudante; solicita la contraseña sin mostrarla y no la agrega al historial de comandos:

```powershell
./scripts/Set-PostgresUserSecret.ps1
```

Evita guardar la contraseña en archivos del repositorio o compartirla. User Secrets es para desarrollo local, no para producción.

## Migraciones y ejecución

Desde la carpeta que contiene `NexoTurno.sln`:

```powershell
dotnet restore NexoTurno.sln
dotnet ef migrations list --project src/NexoTurno.Infrastructure/NexoTurno.Infrastructure.csproj --startup-project src/NexoTurno.Web/NexoTurno.Web.csproj
dotnet ef database update --project src/NexoTurno.Infrastructure/NexoTurno.Infrastructure.csproj --startup-project src/NexoTurno.Web/NexoTurno.Web.csproj
dotnet build NexoTurno.sln
dotnet run --project src/NexoTurno.Web
```

Si NuGet no está accesible y las dependencias ya están en la caché local, puedes restaurar sin consultar la red:

```powershell
dotnet restore NexoTurno.sln --source "$env:USERPROFILE\.nuget\packages" -p:NuGetAudit=false
```

Abre la URL local que indique ASP.NET Core. La aplicación requiere `ConnectionStrings:Postgres` desde User Secrets o variables de entorno.

## Identidad y autorización

- ASP.NET Core Identity guarda usuarios y roles en PostgreSQL.
- Registro e inicio de sesión usan correo, mensajes genéricos ante credenciales inválidas, bloqueo temporal tras cinco intentos fallidos y contraseñas de al menos 12 caracteres.
- Las rutas públicas de cuenta tienen un límite de 12 solicitudes por minuto y dirección IP.
- El rol global `PlatformAdmin` se crea al arrancar. Para asignarlo a una cuenta, registra primero al usuario y configura `Identity:BootstrapAdminEmail` en User Secrets con ese correo; luego reinicia la aplicación. Quita esa configuración después de asignar el rol.
- `TenantMembership` guarda roles por establecimiento (`Owner`, `Administrator`, `Staff`, `Viewer`). La resolución y aplicación de esos permisos en cada solicitud se implementará en la Fase 4.
- Las rutas de panel requieren una sesión; la ruta de administración requiere `PlatformAdmin`.
- Cerrar sesión usa POST con antifalsificación. Los formularios de cuenta incluyen etiquetas, validación asociada a campos y avisos accesibles.

### Recuperar contraseña

El flujo genera un token de un solo uso y envía un enlace por SMTP. Configura `Smtp:Host`, `Smtp:Port`, `Smtp:UseSslOnConnect` y `Smtp:SenderAddress`; usuario y contraseña, si el proveedor los exige, deben guardarse en User Secrets. Define `Identity:PublicOrigin` como la dirección HTTPS pública antes del despliegue. Sin SMTP configurado, la respuesta al navegador sigue siendo genérica y no revela si existe la cuenta, pero el correo no se entrega.

## Modelo relacional inicial

- `Tenant` representa el establecimiento y límite de aislamiento.
- `Customer`, `ServiceCategory`, `Service`, `Employee`, `Resource`, horarios y `Booking` pertenecen a un tenant.
- `EmployeeService` representa la relación muchos a muchos entre empleados y servicios.
- Las claves foráneas compuestas validan que los registros relacionados compartan el mismo tenant.
- Reservas conservan su precio acordado y tienen índices por tenant, fecha, estado y relaciones principales.
- La autorización, los filtros globales de tenant y las reglas contra reservas solapadas se implementan en fases posteriores.

Las preferencias de accesibilidad se asociarán al usuario en una fase posterior.

## Estado

Fase 3: Identity, roles, membresías por tenant y pantallas de cuenta implementados. Las migraciones están aplicadas a la base local. La entrega real de correos de recuperación queda pendiente de configuración SMTP.
