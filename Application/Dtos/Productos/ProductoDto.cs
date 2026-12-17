namespace ApiPresupuestos.Application.Dtos.Productos;

public sealed record ProductoDto(Guid Id, string Nombre, string? Descripcion, decimal Precio);
