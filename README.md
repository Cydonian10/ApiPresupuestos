# ApiPresupuestos

API de ASP.NET Core 10 con Entity Framework Core y PostgreSQL 16.

## Requisitos

- SDK de .NET 10.
- Docker con Docker Compose.
- Herramienta `dotnet-ef` de la misma versión principal que Entity Framework Core:

```bash
dotnet tool install --global dotnet-ef --version 10.0.16
# Si ya está instalada:
dotnet tool update --global dotnet-ef --version 10.0.16
```

Ejecuta los siguientes comandos desde la carpeta `ApiPresupuestos`. Si `dotnet ef` no se encuentra, agrega `~/.dotnet/tools` al PATH según la instalación de .NET.

## Iniciar PostgreSQL y la API

```bash
docker compose up -d
docker compose ps
dotnet restore
dotnet ef database update
dotnet run
```

Compose expone PostgreSQL en `localhost:5432` y conserva los datos en el volumen `postgres_data`. La configuración de desarrollo usa la base, usuario y contraseña `presupuestos`; son credenciales exclusivas para uso local. Si el puerto está ocupado, cambia el puerto publicado en `docker-compose.yml` y el puerto de la cadena de conexión.

La cadena local está en `appsettings.Development.json`. En otros entornos, configura `ConnectionStrings__DefaultConnection` mediante variables de entorno o un gestor de secretos. La API no ejecuta migraciones automáticamente al iniciar. Para detener PostgreSQL sin borrar los datos, usa `docker compose down`.

## Migraciones de Entity Framework Core

El contexto está en `Infrastructure/Persistence/ApplicationDbContext.cs`, las configuraciones de entidades en `Infrastructure/Persistence/Configurations` y las migraciones en `Infrastructure/Persistence/Migrations`. La migración `InitialCreate` crea la tabla `Todos`. Los comandos usan el entorno `Development` por defecto; para otro entorno configura `ASPNETCORE_ENVIRONMENT` y su cadena de conexión antes de ejecutarlos.

### Crear una migración

Después de modificar una entidad o su configuración:

```bash
dotnet ef migrations add NombreDescriptivo --output-dir Infrastructure/Persistence/Migrations
```

Revisa los archivos generados, especialmente cualquier eliminación de tablas o columnas, antes de aplicarlos. Guarda las migraciones junto con los cambios del modelo en el repositorio.

### Consultar y aplicar migraciones

```bash
dotnet ef migrations list
dotnet ef database update
```

`database update` crea la base de datos si no existe y aplica las migraciones pendientes. Para generar un script SQL que puedas revisar antes de ejecutarlo:

```bash
dotnet ef migrations script --idempotent --output migraciones.sql
```

### Revertir una migración aplicada

Para volver a una migración anterior, indica su nombre:

```bash
dotnet ef database update NombreMigracionAnterior
```

Para revertir todas las migraciones usa `dotnet ef database update 0`. Estas operaciones ejecutan los métodos de reversión y pueden eliminar tablas o datos: revisa la migración y respalda la base antes de hacerlo.

### Eliminar la última migración

Si aún no se ha aplicado, elimina la última migración y actualiza el snapshot con:

```bash
dotnet ef migrations remove
```

Si ya se aplicó, primero revierte la base a la migración anterior y después ejecuta el comando anterior. Si se compartió o aplicó en otros entornos, es preferible crear una nueva migración correctiva para mantener el historial coherente. No borres los archivos de migración manualmente.
