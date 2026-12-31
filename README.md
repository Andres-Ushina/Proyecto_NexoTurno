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
- `TenantMembership` guarda roles por establecimiento (`Owner`, `Administrator`, `Staff`, `Viewer`) asociados a una única cuenta global de Identity.
- La ruta `/establecimientos/{tenantSlug}/panel` resuelve el establecimiento activo y requiere una membresía válida; `PlatformAdmin` puede acceder a cualquier tenant activo.
- EF Core aplica filtros globales a las entidades de tenant. Las operaciones de escritura futuras también deberán comprobar explícitamente la pertenencia del recurso antes de modificarlo o eliminarlo.
- El middleware de tenant corre después de routing y autenticación y antes de autorización. No se usa el slug como prueba de autorización.
- Cerrar sesión usa POST con antifalsificación. Los formularios de cuenta incluyen etiquetas, validación asociada a campos y avisos accesibles.

### Recuperar contraseña

El flujo genera un token de un solo uso y envía un enlace por SMTP. Configura `Smtp:Host`, `Smtp:Port`, `Smtp:UseSslOnConnect` y `Smtp:SenderAddress`; usuario y contraseña, si el proveedor los exige, deben guardarse en User Secrets. Define `Identity:PublicOrigin` como la dirección HTTPS pública antes del despliegue. Sin SMTP configurado, la respuesta al navegador sigue siendo genérica y no revela si existe la cuenta, pero el correo no se entrega.

## Modelo relacional inicial

- `Tenant` representa el establecimiento y límite de aislamiento.
- `Customer`, `ServiceCategory`, `Service`, `Employee`, `Resource`, horarios y `Booking` pertenecen a un tenant.
- `EmployeeService` representa la relación muchos a muchos entre empleados y servicios.
- El propietario autenticado puede registrar establecimientos en `/establecimientos/registrar`; el servidor crea una membresía `Owner` para la cuenta global y genera un slug único.
- La administración del establecimiento se organiza en `/establecimientos/{tenantSlug}/gestion`, protegida por la política `TenantAdministrator`.
- El panel personal enumera todos los establecimientos activos asociados a la cuenta autenticada; cada acceso conserva su slug de tenant.
- Clientes usan búsqueda y paginación; servicios pueden asociarse a una categoría; empleados pueden asociarse a servicios; recursos pueden activarse o desactivarse.
- La primera configuración de horarios admite un intervalo continuo por día para el establecimiento y por empleado. Índices únicos evitan guardar más de uno por día.
- `Customer.UserId` y `Employee.UserId` son vínculos opcionales a la cuenta global. Los índices únicos por tenant permiten a una misma cuenta ser cliente en varios establecimientos y empleado en otro.
- Las claves foráneas compuestas validan que los registros relacionados compartan el mismo tenant.
- Reservas conservan su precio acordado y tienen índices por tenant, fecha, estado y relaciones principales.
- La modalidad inicial de reserva sigue siendo un intervalo de fecha y hora; modelos de estadía hotelera u otras modalidades quedan para una fase posterior.

Las preferencias de accesibilidad se asociarán al usuario en una fase posterior.

## Estado

Fase 5 (módulos administrativos): alta de establecimientos y administración inicial de clientes, categorías, servicios, empleados, recursos y horarios implementadas. Las migraciones `AddTenantBusinessDetails` y `EnforceOneScheduleIntervalPerDay` están aplicadas a la base local. El catálogo público, el flujo de reservas, horarios especiales, reportes, MongoDB y Docker siguen pendientes. La entrega real de correos de recuperación requiere configuración SMTP.
