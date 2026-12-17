# ApiPresupuestos

API de ASP.NET Core 10 con Entity Framework Core y PostgreSQL 16.

## Cómo funciona la API

Las capas comparten un proyecto. Las carpetas y los espacios de nombres indican dónde va cada responsabilidad.

- **Domain** contiene las entidades `Todo` y `Producto`, el estado `TodoStatus`.
- **Application** contiene el mediador, los comandos y consultas con sus handlers, los DTO de resultado, los mappers y las interfaces de repositorio. Cada comando declara los datos que necesita para solicitar un cambio.
- **Infrastructure** implementa los repositorios con EF Core y PostgreSQL.
- **Presentations** contiene los controladores, los DTO de entrada HTTP y sus validadores. El controlador valida la solicitud, construye el comando y devuelve el resultado como respuesta HTTP.

### Sigue una consulta paso a paso

Al recibir `GET /api/Todos/{id}`, el controlador ejecuta esta línea.

```csharp
var todo = await mediator.SendAsync(new GetTodoQuery(id), cancellationToken);
```

1. `GetTodoQuery` guarda el identificador. Al implementar `IRequest<TodosDto?>` indica que el resultado puede ser una tarea o `null`.
2. `Mediator` busca en el contenedor de .NET el adaptador registrado con la clave `typeof(GetTodoQuery)`. La clave permite distinguir solicitudes aunque devuelvan el mismo tipo.
3. .NET inyecta `GetTodoHandler` en el adaptador y `ITodoRepository` en el handler. El adaptador llama a `HandleAsync` con la consulta concreta y el token de cancelación.
4. El handler consulta el repositorio y convierte la entidad en un DTO. El controlador responde con 200 si la encontró o 404 si recibió `null`.

### Agregar un caso de uso

Para practicar, puedes implementar una consulta que cuente las tareas. Este ejemplo cuenta en memoria para reutilizar el repositorio actual. Para tablas grandes conviene contar directamente en la base de datos.

1. Crea la carpeta `Application/UseCases/Todos/Queries/CountTodos`.
2. Define la solicitud y su handler en dos archivos con el mismo espacio de nombres. Aquí se muestran juntos.

```csharp
using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Repositories.Todos;

namespace ApiPresupuestos.Application.UseCases.Todos.Queries.CountTodos;

public sealed record CountTodosQuery() : IRequest<int>;

public sealed class CountTodosHandler(ITodoRepository repository)
    : IRequestHandler<CountTodosQuery, int>
{
    public async Task<int> HandleAsync(CountTodosQuery request, CancellationToken cancellationToken)
    {
        var todos = await repository.GetAllAsync(cancellationToken);
        return todos.Count;
    }
}
```

3. Importa el espacio de nombres en el controlador y llama a `await mediator.SendAsync(new CountTodosQuery(), cancellationToken)` desde una acción.
4. Reinicia la API. `AddApplication()` inspecciona los tipos del proyecto al arrancar y exige un único handler por solicitud concreta. El registro es automático para los handlers. Los repositorios y validadores se registran explícitamente en sus respectivas capas.

El tiempo de vida `Scoped` permite que los handlers de una misma petición HTTP compartan el repositorio y el contexto de EF Core. El mediador obtiene los servicios dentro de esa petición.

### Comprobar el flujo

Ejecuta desde la carpeta de la API con el SDK de .NET 10.

```bash
dotnet build
dotnet run --file Tests/Todos.cs
```

La prueba llama directamente al controlador con un repositorio en memoria. Comprueba las cinco operaciones, los datos inválidos, los identificadores inexistentes y la cancelación. Para probar HTTP con PostgreSQL, inicia la API y ejecuta en orden las solicitudes de `ApiPresupuestos.http` con REST Client de VS Code. La última elimina la tarea de ejemplo.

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
