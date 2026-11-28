namespace ParfumsManager.Application.Features.Ventas.Commands.RegistrarVenta;

public sealed record RegistrarVentaCommand(
    Guid PerfumeriaId,
    Guid UsuarioId,
    IReadOnlyCollection<RegistrarVentaDetalleCommand> Detalles,
    IReadOnlyCollection<DescuentoVentaCommand>? Descuentos = null);

public sealed record RegistrarVentaDetalleCommand(
    Guid PresentacionId,
    int Cantidad);

public sealed record DescuentoVentaCommand(
    Guid PresentacionId,
    decimal DescuentoUnitario);