namespace ParfumsManager.Application.Features.Ventas.Queries.ObtenerHistorialVentas;

public sealed record ObtenerHistorialVentasQuery(
    Guid PerfumeriaId,
    Guid UsuarioId,
    DateTime? Desde = null,
    DateTime? Hasta = null);

public sealed record VentaHistorialDto(
    Guid Id,
    Guid PerfumeriaId,
    Guid UsuarioId,
    DateTimeOffset FechaVenta,
    decimal Subtotal,
    decimal DescuentoTotal,
    decimal Total,
    IReadOnlyCollection<VentaHistorialDetalleDto> Detalles);

public sealed record VentaHistorialDetalleDto(
    Guid Id,
    Guid ProductoId,
    Guid PresentacionId,
    string Marca,
    string NombreProducto,
    string TipoPerfume,
    string Concentracion,
    string TipoPresentacion,
    decimal VolumenMl,
    int Cantidad,
    decimal PrecioUnitario,
    decimal DescuentoUnitario,
    decimal Subtotal,
    decimal Total);