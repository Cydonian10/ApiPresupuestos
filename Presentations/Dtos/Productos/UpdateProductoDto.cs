namespace ApiPresupuestos.Presentations.Dtos.Productos;

public sealed class UpdateProductoDto
{
    public required string Nombre { get; init; }
    public string? Descripcion { get; init; }
    public required decimal Precio { get; init; }
}
