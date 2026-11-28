using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Abstractions.Persistence.Inventario;

public interface IInventarioRepository
{
    Task<IReadOnlyList<InventarioPresentacionDto>> ObtenerInventarioAsync(
        Guid perfumeriaId,
        CancellationToken cancellationToken = default);

    Task<InventarioProducto?> ObtenerPorPresentacionAsync(
        Guid perfumeriaId,
        Guid presentacionId,
        CancellationToken cancellationToken = default);

    Task<InventarioDecant?> ObtenerDecantPorPresentacionAsync(
        Guid perfumeriaId,
        Guid presentacionDecantId,
        CancellationToken cancellationToken = default);

    Task BloquearInventariosProductoAsync(
        IReadOnlyCollection<Guid> presentacionIds,
        CancellationToken cancellationToken = default);

    Task BloquearInventariosDecantAsync(
        IReadOnlyCollection<Guid> presentacionIds,
        CancellationToken cancellationToken = default);
}
