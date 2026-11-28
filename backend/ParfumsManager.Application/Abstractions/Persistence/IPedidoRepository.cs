using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IPedidoRepository
{
    void Agregar(Pedido pedido);

    Task<Pedido?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken = default);

    Task<Pedido?> ObtenerPorIdConBloqueoAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Pedido>> ObtenerPedidosAsync(
        Guid perfumeriaId,
        EstadoPedido? estado = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteNumeroPedidoAsync(
        Guid perfumeriaId,
        string numeroPedido,
        CancellationToken cancellationToken = default);
}