
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Queries.ObtenerPedidoPorId;

public sealed class ObtenerPedidoPorIdHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IPedidoRepository _pedidoRepository;

    public ObtenerPedidoPorIdHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IPedidoRepository pedidoRepository)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _pedidoRepository = pedidoRepository;
    }

    public async Task<Pedido> EjecutarAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (pedidoId == Guid.Empty)
            throw new ArgumentException("El identificador del pedido no es válido.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El usuario autenticado no es válido.");

        var membresia = await _perfumeriaRepository.ObtenerMembresiaAsync(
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

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(
            perfumeriaId,
            pedidoId,
            cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("No se encontró el pedido.");

        return pedido;
    }
}

