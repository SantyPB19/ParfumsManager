using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Commands.RegistrarRecogidaPedido;

public sealed class RegistrarRecogidaPedidoHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IVentaRepository _ventaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarRecogidaPedidoHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IPedidoRepository pedidoRepository,
        IInventarioRepository inventarioRepository,
        IVentaRepository ventaRepository,
        IUnitOfWork unitOfWork)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _pedidoRepository = pedidoRepository;
        _inventarioRepository = inventarioRepository;
        _ventaRepository = ventaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Venta> EjecutarAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        Guid domiciliarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (pedidoId == Guid.Empty)
            throw new ArgumentException("El pedido es obligatorio.");

        if (domiciliarioId == Guid.Empty)
            throw new ArgumentException("El domiciliario es obligatorio.");

        var membresia = await _perfumeriaRepository.ObtenerMembresiaAsync(
            perfumeriaId,
            domiciliarioId,
            cancellationToken);

        if (membresia is null ||
            membresia.Estado != EstadoMembresia.Activa ||
            !membresia.Perfumeria.Activa)
        {
            throw new UnauthorizedAccessException(
                "El domiciliario no tiene una membresía activa en esta perfumería.");
        }

        if (membresia.Rol != RolPerfumeria.Domiciliario)
        {
            throw new UnauthorizedAccessException(
                "Solo el domiciliario asignado puede registrar la recogida.");
        }

        Venta? ventaRegistrada = null;

        await _unitOfWork.EjecutarEnTransaccionAsync(
            async ct =>
            {
                // Bloqueamos el pedido antes de validar su estado.
                // Esto evita que dos solicitudes recojan el mismo pedido.
                var pedido = await _pedidoRepository.ObtenerPorIdConBloqueoAsync(
                    perfumeriaId,
                    pedidoId,
                    ct);

                if (pedido is null)
                    throw new KeyNotFoundException("El pedido no existe.");

                if (pedido.Estado != EstadoPedido.ListoParaRecoger)
                {
                    throw new InvalidOperationException(
                        "El pedido debe estar listo para recoger y no debe haber sido recogido previamente.");
                }

                if (pedido.VentaId.HasValue)
                {
                    throw new InvalidOperationException(
                        "El pedido ya tiene una venta asociada.");
                }

                if (pedido.Entrega is null)
                {
                    throw new InvalidOperationException(
                        "El pedido no tiene información de entrega.");
                }

                if (pedido.Entrega.DomiciliarioId != domiciliarioId)
                {
                    throw new UnauthorizedAccessException(
                        "Este pedido no está asignado a este domiciliario.");
                }

                if (pedido.Entrega.Estado != EstadoEntrega.DomiciliarioAsignado)
                {
                    throw new InvalidOperationException(
                        "La entrega no está en estado de domiciliario asignado.");
                }

                if (pedido.Detalles.Count == 0)
                {
                    throw new InvalidOperationException(
                        "El pedido no contiene productos.");
                }

                var presentacionIds = pedido.Detalles
                    .Select(x => x.PresentacionId)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToArray();

                // Bloqueamos ambos tipos de inventario en orden fijo.
                await _inventarioRepository.BloquearInventariosProductoAsync(
                    presentacionIds,
                    ct);

                await _inventarioRepository.BloquearInventariosDecantAsync(
                    presentacionIds,
                    ct);

                // La venta queda asociada al usuario domiciliario
                // que registra físicamente la recogida.
                var venta = new Venta(perfumeriaId, domiciliarioId);

                foreach (var detalle in pedido.Detalles)
                {
                    if (detalle.Cantidad <= 0)
                    {
                        throw new InvalidOperationException(
                            "El pedido contiene una cantidad de producto no válida.");
                    }

                    if (detalle.PrecioUnitario < 0 ||
                        detalle.DescuentoUnitario < 0 ||
                        detalle.DescuentoUnitario > detalle.PrecioUnitario)
                    {
                        throw new InvalidOperationException(
                            "El pedido contiene precios o descuentos no válidos.");
                    }

                    switch (detalle.TipoPresentacion)
                    {
                        case "FrascoCompleto":
                        {
                            var inventario =
                                await _inventarioRepository.ObtenerPorPresentacionAsync(
                                    perfumeriaId,
                                    detalle.PresentacionId,
                                    ct);

                            if (inventario is null)
                            {
                                throw new InvalidOperationException(
                                    $"No existe inventario de frasco completo para {detalle.NombreProducto}.");
                            }

                            var presentacion = inventario.Presentacion;
                            var producto = presentacion.Producto;

                            if (!presentacion.Activa || !producto.Activo)
                            {
                                throw new InvalidOperationException(
                                    $"El producto {detalle.NombreProducto} o su presentación está inactivo.");
                            }

                            if (inventario.UnidadesDisponibles < detalle.Cantidad)
                            {
                                throw new InvalidOperationException(
                                    $"No hay existencias suficientes de {detalle.NombreProducto}. " +
                                    $"Disponibles: {inventario.UnidadesDisponibles}. " +
                                    $"Solicitadas: {detalle.Cantidad}.");
                            }

                            inventario.RegistrarSalida(
                                detalle.Cantidad,
                                $"Recogida del pedido {pedido.NumeroPedido}",
                                domiciliarioId);

                            break;
                        }

                        case "Decant":
                        {
                            var inventario =
                                await _inventarioRepository.ObtenerDecantPorPresentacionAsync(
                                    perfumeriaId,
                                    detalle.PresentacionId,
                                    ct);

                            if (inventario is null)
                            {
                                throw new InvalidOperationException(
                                    $"No existe inventario de decant para {detalle.NombreProducto}.");
                            }

                            var presentacion = inventario.Presentacion;
                            var producto = presentacion.Producto;

                            if (!presentacion.Activa || !producto.Activo)
                            {
                                throw new InvalidOperationException(
                                    $"El producto {detalle.NombreProducto} o su presentación está inactivo.");
                            }

                            if (inventario.UnidadesDisponibles < detalle.Cantidad)
                            {
                                throw new InvalidOperationException(
                                    $"No hay existencias suficientes del decant de {detalle.NombreProducto}. " +
                                    $"Disponibles: {inventario.UnidadesDisponibles}. " +
                                    $"Solicitadas: {detalle.Cantidad}.");
                            }

                            inventario.RegistrarSalida(
                                detalle.Cantidad,
                                $"Recogida del pedido {pedido.NumeroPedido}",
                                domiciliarioId);

                            break;
                        }

                        default:
                            throw new InvalidOperationException(
                                $"El tipo de presentación '{detalle.TipoPresentacion}' no es válido.");
                    }

                    // Se utilizan los snapshots del pedido.
                    // No se consulta el precio actual para generar la venta.
                    venta.AgregarDetalle(
                        detalle.ProductoId,
                        detalle.PresentacionId,
                        detalle.Marca,
                        detalle.NombreProducto,
                        detalle.TipoPerfume,
                        detalle.Concentracion,
                        detalle.TipoPresentacion,
                        detalle.VolumenMl,
                        detalle.Cantidad,
                        detalle.PrecioUnitario,
                        detalle.DescuentoUnitario);
                }

                // Se registra la venta y los dos estados de recogida
                // dentro de la misma transacción.
                _ventaRepository.Agregar(venta);

                pedido.Entrega.RegistrarRecogida(domiciliarioId);
                pedido.RegistrarRecogida(venta.Id);

                ventaRegistrada = venta;
            },
            cancellationToken);

        return ventaRegistrada
            ?? throw new InvalidOperationException(
                "No fue posible registrar la venta de la recogida.");
    }
}