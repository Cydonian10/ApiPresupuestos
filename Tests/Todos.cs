#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:project ../ApiPresupuestos.csproj

using ApiPresupuestos.Application;
using ApiPresupuestos.Application.Common.Mediator;
using ApiPresupuestos.Application.Dtos.Todos;
using ApiPresupuestos.Application.UseCases.Todos.Queries.ListTodos;
using ApiPresupuestos.Domain.Entities;
using ApiPresupuestos.Domain.Enums;
using ApiPresupuestos.Application.Repositories.Todos;
using ApiPresupuestos.Presentations;
using ApiPresupuestos.Presentations.Controllers;
using ApiPresupuestos.Presentations.Dtos.Todos;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPresentation();
builder.Services.AddApplication();
builder.Services.AddScoped<ITodoRepository, MemoryRepository>();
await using var app = builder.Build();
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var controller = ActivatorUtilities.CreateInstance<TodosController>(services);
controller.ControllerContext = new ControllerContext
{
    HttpContext = new DefaultHttpContext { RequestServices = services }
};

using var source = new CancellationTokenSource();
var token = source.Token;
var date = DateTimeOffset.Parse("2027-03-01T10:00:00-05:00");
var create = new CreateTodoDto { Title = "Presupuesto", DueDate = date };
var created = (CreatedAtActionResult)(await controller.Create(create, token)).Result!;
var todo = (TodosDto)created.Value!;
Check(created.StatusCode == 201 && created.RouteValues!["id"]!.Equals(todo.Id), "Crear y devolver el identificador");
Check(todo.DueDate.Offset == TimeSpan.Zero && todo.DueDate == date, "Convertir la fecha a UTC");

var list = (OkObjectResult)(await controller.GetAll(token)).Result!;
Check(((IReadOnlyList<TodosDto>)list.Value!).Single().Id == todo.Id, "Listar");
var repository = (MemoryRepository)services.GetRequiredService<ITodoRepository>();
Check(repository.LastToken == token, "Propagar la cancelación al repositorio");

var update = new UpdateTodoDto { Title = "Listo", DueDate = date, Status = TodoStatus.Completed };
Check((await controller.Update(todo.Id, update, token)).Result is OkObjectResult, "Actualizar");
var found = (OkObjectResult)(await controller.GetById(todo.Id, token)).Result!;
Check(found.Value is TodosDto { Completed: true, Title: "Listo" }, "Consultar por id");
Check(await controller.Delete(todo.Id, token) is NoContentResult, "Eliminar");
Check((await controller.GetById(todo.Id, token)).Result is NotFoundResult, "Consultar inexistente");
Check((await controller.Update(todo.Id, update, token)).Result is NotFoundResult, "Actualizar inexistente");
Check(await controller.Delete(todo.Id, token) is NotFoundResult, "Eliminar inexistente");

create.Title = "";
Check((await controller.Create(create, token)).Result is ObjectResult { StatusCode: 400 }, "Rechazar título vacío");
controller.ModelState.Clear();
update.Status = (TodoStatus)99;
Check((await controller.Update(todo.Id, update, token)).Result is ObjectResult { StatusCode: 400 }, "Rechazar estado inválido");

source.Cancel();
try
{
    await services.GetRequiredService<IMediator>().SendAsync(new ListTodosQuery(), token);
    throw new Exception("La consulta cancelada se ejecutó.");
}
catch (OperationCanceledException ex) when (ex.CancellationToken == token)
{
    Console.WriteLine("OK - Cancelación");
}

static void Check(bool passed, string scenario)
{
    if (!passed) throw new Exception(scenario);
    Console.WriteLine($"OK - {scenario}");
}

sealed class MemoryRepository : ITodoRepository
{
    private readonly Dictionary<Guid, Todo> items = [];
    public CancellationToken LastToken { get; private set; }

    public Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken)
    {
        LastToken = cancellationToken;
        return Task.FromResult<IReadOnlyList<Todo>>(items.Values.ToList());
    }

    public Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(items.GetValueOrDefault(id));

    public Task CreateAsync(Todo todo, CancellationToken cancellationToken)
    {
        items.Add(todo.Id, todo);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Todo todo, CancellationToken cancellationToken)
    {
        items[todo.Id] = todo;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Todo todo, CancellationToken cancellationToken)
    {
        items.Remove(todo.Id);
        return Task.CompletedTask;
    }
}
