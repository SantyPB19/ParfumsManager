
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Commands.ConfirmarPedido;

public sealed class ConfirmarPedidoHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ConfirmarPedidoHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IPedidoRepository pedidoRepository,
        IInventarioRepository inventarioRepository,
        IUnitOfWork unitOfWork)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _pedidoRepository = pedidoRepository;
        _inventarioRepository = inventarioRepository;
        _unitOfWork = unitOfWork;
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
            throw new ArgumentException("El pedido no es válido.");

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
                "El usuario no tiene permisos para confirmar pedidos.");
        }

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(
            perfumeriaId,
            pedidoId,
            cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("No se encontró el pedido.");

        if (pedido.Detalles.Count == 0)
            throw new InvalidOperationException(
                "No se puede confirmar un pedido sin productos.");

        await _unitOfWork.EjecutarEnTransaccionAsync(
            async ct =>
            {
                var presentacionIds = pedido.Detalles
                    .Select(d => d.PresentacionId)
                    .Distinct()
                    .ToArray();

                // Bloqueamos las existencias durante la validación.
                // Esto NO descuenta ni reserva inventario.
                await _inventarioRepository.BloquearInventariosProductoAsync(
                    presentacionIds,
                    ct);

                await _inventarioRepository.BloquearInventariosDecantAsync(
                    presentacionIds,
                    ct);

                foreach (var detalle in pedido.Detalles)
                {
                    if (detalle.TipoPresentacion == "FrascoCompleto")
                    {
                        var inventario =
                            await _inventarioRepository.ObtenerPorPresentacionAsync(
                                perfumeriaId,
                                detalle.PresentacionId,
                                ct);

                        if (inventario is null)
                        {
                            throw new InvalidOperationException(
                                $"No existe inventario para el perfume {detalle.NombreProducto}.");
                        }

                        if (!inventario.Presentacion.Activa ||
                            !inventario.Presentacion.Producto.Activo)
                        {
                            throw new InvalidOperationException(
                                $"El perfume {detalle.NombreProducto} ya no está disponible.");
                        }

                        if (inventario.UnidadesDisponibles < detalle.Cantidad)
                        {
                            throw new InvalidOperationException(
                                $"Existencias insuficientes para {detalle.NombreProducto}. " +
                                $"Solicitadas: {detalle.Cantidad}. " +
                                $"Disponibles: {inventario.UnidadesDisponibles}.");
                        }
                    }
                    else if (detalle.TipoPresentacion == "Decant")
                    {
                        var inventario =
                            await _inventarioRepository.ObtenerDecantPorPresentacionAsync(
                                perfumeriaId,
                                detalle.PresentacionId,
                                ct);

                        if (inventario is null)
                        {
                            throw new InvalidOperationException(
                                $"No existe inventario de decants para {detalle.NombreProducto}.");
                        }

                        if (!inventario.Presentacion.Activa ||
                            !inventario.Presentacion.Producto.Activo)
                        {
                            throw new InvalidOperationException(
                                $"El perfume {detalle.NombreProducto} ya no está disponible.");
                        }

                        if (inventario.UnidadesDisponibles < detalle.Cantidad)
                        {
                            throw new InvalidOperationException(
                                $"Existencias insuficientes de decants para {detalle.NombreProducto}. " +
                                $"Solicitados: {detalle.Cantidad}. " +
                                $"Disponibles: {inventario.UnidadesDisponibles}.");
                        }
                    }
                    else
                    {
                        throw new InvalidOperationException(
                            $"El tipo de presentación de {detalle.NombreProducto} no es válido.");
                    }
                }

                // Todas las existencias fueron verificadas.
                // Confirmar no genera venta ni descuenta inventario.
                pedido.Confirmar();
            },
            cancellationToken);

        return pedido;
    }
}
