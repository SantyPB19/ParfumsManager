using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Commands.CrearPedido;

public sealed class CrearPedidoHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IProductoRepository _productoRepository;
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPedidoHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IProductoRepository productoRepository,
        IInventarioRepository inventarioRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _productoRepository = productoRepository;
        _inventarioRepository = inventarioRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Pedido> EjecutarAsync(
        CrearPedidoCommand command,
        CancellationToken cancellationToken = default)
    {
        ValidarComando(command);

        var membresia = await _perfumeriaRepository.ObtenerMembresiaAsync(
            command.PerfumeriaId,
            command.UsuarioId,
            cancellationToken);

        if (membresia is null ||
            membresia.Estado != EstadoMembresia.Activa ||
            !membresia.Perfumeria.Activa)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene una membresía activa en una perfumería activa.");
        }

        if (membresia.Rol is not RolPerfumeria.Propietario
            and not RolPerfumeria.Administrador
            and not RolPerfumeria.Vendedor)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene permisos para crear pedidos.");
        }

        var puedeAplicarDescuentos =
            membresia.Rol is RolPerfumeria.Propietario
                or RolPerfumeria.Administrador;

        var lineas = command.Detalles
            .GroupBy(x => x.PresentacionId)
            .Select(g => new CrearPedidoDetalleCommand(
                g.Key,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.DescuentoUnitario * x.Cantidad) /
                    g.Sum(x => x.Cantidad)))
            .ToList();

        if (!puedeAplicarDescuentos &&
            lineas.Any(x => x.DescuentoUnitario > 0))
        {
            throw new UnauthorizedAccessException(
                "Solo el propietario o administrador puede autorizar descuentos.");
        }

        var pedido = new Pedido(
            command.PerfumeriaId,
            GenerarNumeroPedido(),
            command.UsuarioId,
            command.ClienteNombre,
            command.ClienteTelefono,
            command.ClienteCorreo,
            command.MetodoPago,
            command.CostoDomicilio,
            command.ClienteUsuarioId);

        var entrega = new PedidoEntrega(
            pedido.Id,
            command.Direccion,
            command.Ciudad,
            command.Barrio,
            command.Indicaciones);

        pedido.EstablecerEntrega(entrega);

        foreach (var linea in lineas)
        {
            if (linea.PresentacionId == Guid.Empty)
                throw new ArgumentException(
                    "Una presentación del pedido no es válida.");

            if (linea.Cantidad <= 0)
                throw new ArgumentException(
                    "Las cantidades deben ser mayores que cero.");

            if (linea.DescuentoUnitario < 0)
                throw new ArgumentException(
                    "Los descuentos no pueden ser negativos.");

            var inventarioCompleto =
                await _inventarioRepository.ObtenerPorPresentacionAsync(
                    command.PerfumeriaId,
                    linea.PresentacionId,
                    cancellationToken);

            var inventarioDecant = inventarioCompleto is null
                ? await _inventarioRepository.ObtenerDecantPorPresentacionAsync(
                    command.PerfumeriaId,
                    linea.PresentacionId,
                    cancellationToken)
                : null;

            if (inventarioCompleto is null &&
                inventarioDecant is null)
            {
                throw new InvalidOperationException(
                    $"No se encontró una presentación con inventario válido: {linea.PresentacionId}.");
            }

            var presentacion = inventarioCompleto?.Presentacion
                ?? inventarioDecant!.Presentacion;

            var producto = presentacion.Producto;

            if (!producto.Activo || !presentacion.Activa)
            {
                throw new InvalidOperationException(
                    "No se puede agregar un producto o presentación inactiva.");
            }

            var unidadesDisponibles = inventarioCompleto?.UnidadesDisponibles
                ?? inventarioDecant!.UnidadesDisponibles;

            if (linea.Cantidad > unidadesDisponibles)
            {
                throw new InvalidOperationException(
                    $"Existencias insuficientes para {producto.Marca} {producto.Nombre}, presentación de {presentacion.VolumenMl} ml. Disponibles: {unidadesDisponibles}.");
            }

            if (linea.DescuentoUnitario > presentacion.PrecioVenta)
            {
                throw new ArgumentException(
                    $"El descuento supera el precio de {producto.Marca} {producto.Nombre}.");
            }

            var detalle = new PedidoDetalle(
                pedido.Id,
                producto.Id,
                presentacion.Id,
                producto.Marca,
                producto.Nombre,
                producto.Tipo.ToString(),
                producto.Concentracion,
                presentacion.Tipo.ToString(),
                presentacion.VolumenMl,
                linea.Cantidad,
                presentacion.PrecioVenta,
                linea.DescuentoUnitario);

            pedido.AgregarDetalle(detalle);
        }

        _pedidoRepository.Agregar(pedido);

        await _unitOfWork.EjecutarEnTransaccionAsync(
            _ => Task.CompletedTask,
            cancellationToken);

        return pedido;
    }

    private static void ValidarComando(CrearPedidoCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.");

        if (command.UsuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario creador es obligatorio.");

        if (command.ClienteUsuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario cliente no es válido.");

        if (string.IsNullOrWhiteSpace(command.ClienteNombre))
            throw new ArgumentException(
                "El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.ClienteTelefono))
            throw new ArgumentException(
                "El teléfono del cliente es obligatorio.");

        if (!Enum.IsDefined(command.MetodoPago))
            throw new ArgumentException(
                "El método de pago no es válido.");

        if (command.CostoDomicilio < 0)
            throw new ArgumentException(
                "El costo de domicilio no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(command.Direccion))
            throw new ArgumentException(
                "La dirección de entrega es obligatoria.");

        if (string.IsNullOrWhiteSpace(command.Ciudad))
            throw new ArgumentException(
                "La ciudad es obligatoria.");

        if (command.Detalles is null || command.Detalles.Count == 0)
            throw new ArgumentException(
                "El pedido debe contener al menos un producto.");

        if (command.Detalles.Any(x => x.PresentacionId == Guid.Empty))
            throw new ArgumentException(
                "Una presentación no es válida.");

        if (command.Detalles.Any(x => x.Cantidad <= 0))
            throw new ArgumentException(
                "Las cantidades deben ser mayores que cero.");

        if (command.Detalles.Any(x => x.DescuentoUnitario < 0))
            throw new ArgumentException(
                "Los descuentos no pueden ser negativos.");
    }

    private static string GenerarNumeroPedido() =>
        $"PED-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"
            [..^8].ToUpperInvariant();
}