using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Api.Contracts.Pedidos;

public sealed record CrearPedidoRequest(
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
    IReadOnlyCollection<CrearPedidoDetalleRequest> Detalles);

public sealed record CrearPedidoDetalleRequest(
    Guid PresentacionId,
    int Cantidad,
    decimal DescuentoUnitario = 0);