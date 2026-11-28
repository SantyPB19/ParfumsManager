using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Commands.CrearPedido;

public sealed record CrearPedidoCommand(
    Guid PerfumeriaId,
    Guid UsuarioId,
    Guid? ClienteUsuarioId,
    string ClienteNombre,
    string ClienteTelefono,
    string? ClienteCorreo,
    MetodoPago MetodoPago,
    decimal CostoDomicilio,
    string Direccion,
    string Ciudad,
    string? Barrio,
    string? Indicaciones,
    IReadOnlyCollection<CrearPedidoDetalleCommand> Detalles);

public sealed record CrearPedidoDetalleCommand(
    Guid PresentacionId,
    int Cantidad,
    decimal DescuentoUnitario = 0);