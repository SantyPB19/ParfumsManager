
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Queries.ObtenerPedidos;

public sealed class ObtenerPedidosHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IPedidoRepository _pedidoRepository;

    public ObtenerPedidosHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IPedidoRepository pedidoRepository)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _pedidoRepository = pedidoRepository;
    }

    public async Task<IReadOnlyList<Pedido>> EjecutarAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        EstadoPedido? estado = null,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario autenticado no es válido.");

        if (estado.HasValue && !Enum.IsDefined(estado.Value))
            throw new ArgumentException(
                "El estado del pedido no es válido.");

        var membresia =
            await _perfumeriaRepository.ObtenerMembresiaAsync(
                perfumeriaId,
                usuarioId,
                cancellationToken);

        if (membresia is null ||
            membresia.Estado != EstadoMembresia.Activa ||
            !membresia.Perfumeria.Activa)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene acceso a esta perfumería.");
        }

        if (membresia.Rol is not RolPerfumeria.Propietario
            and not RolPerfumeria.Administrador
            and not RolPerfumeria.Vendedor)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene permisos para consultar pedidos.");
        }

        return await _pedidoRepository.ObtenerPedidosAsync(
            perfumeriaId,
            estado,
            cancellationToken);
    }
}
