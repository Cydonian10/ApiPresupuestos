using ApiPresupuestos.Domain.Repositories.Todos;
using ApiPresupuestos.Domain.Dtos.Todos;
using ApiPresupuestos.Domain.UseCases.Todos;
using ApiPresupuestos.Infrastructure.Persistence;
using ApiPresupuestos.Infrastructure.Repositories.Todos;
using ApiPresupuestos.Presentations.Validations.Todos;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta la cadena de conexión DefaultConnection.");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<IValidator<CreateTodoDto>, CreateTodoValidator>();
builder.Services.AddScoped<IValidator<UpdateTodoDto>, UpdateTodoValidator>();
builder.Services.AddScoped<CreateTodoUseCase>();
builder.Services.AddScoped<DeleteTodoUseCase>();
builder.Services.AddScoped<GetTodoUseCase>();
builder.Services.AddScoped<ListTodosUseCase>();
builder.Services.AddScoped<UpdateTodoUseCase>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
