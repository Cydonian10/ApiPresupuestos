namespace ApiPresupuestos.Presentations.Dtos.Productos;

public sealed class CreateProductoDto
{
    public required string Nombre { get; init; }
    public string? Descripcion { get; init; }
    public required decimal Precio { get; init; }
}
