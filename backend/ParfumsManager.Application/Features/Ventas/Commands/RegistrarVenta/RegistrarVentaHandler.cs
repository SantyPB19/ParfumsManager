
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Ventas.Commands.RegistrarVenta;

public sealed class RegistrarVentaHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IInventarioRepository _inventarioRepository;
    private readonly IVentaRepository _ventaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarVentaHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IInventarioRepository inventarioRepository,
        IVentaRepository ventaRepository,
        IUnitOfWork unitOfWork)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _inventarioRepository = inventarioRepository;
        _ventaRepository = ventaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Venta> EjecutarAsync(
        RegistrarVentaCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (command.UsuarioId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio.");

        if (command.Detalles is null || command.Detalles.Count == 0)
            throw new ArgumentException("La venta debe contener productos.");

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
                "El usuario no tiene permisos para registrar ventas.");
        }

        var puedeAplicarDescuentos =
            membresia.Rol is RolPerfumeria.Propietario
                or RolPerfumeria.Administrador;

        var lineas = command.Detalles
            .GroupBy(x => x.PresentacionId)
            .Select(g => new RegistrarVentaDetalleCommand(
                g.Key,
                g.Sum(x => x.Cantidad)))
            .ToList();

        if (lineas.Any(x => x.PresentacionId == Guid.Empty))
            throw new ArgumentException("Una presentación no es válida.");

        if (lineas.Any(x => x.Cantidad <= 0))
            throw new ArgumentException(
                "Las cantidades deben ser mayores que cero.");

        var descuentos = command.Descuentos?.ToList()
            ?? new List<DescuentoVentaCommand>();

        if (descuentos.Any(x => x.PresentacionId == Guid.Empty))
            throw new ArgumentException(
                "Una presentación de descuento no es válida.");

        if (descuentos.Any(x => x.DescuentoUnitario < 0))
            throw new ArgumentException(
                "Los descuentos no pueden ser negativos.");

        if (descuentos.GroupBy(x => x.PresentacionId)
            .Any(g => g.Count() > 1))
        {
            throw new ArgumentException(
                "No se puede enviar más de un descuento para la misma presentación.");
        }

        if (descuentos.Any(x =>
                !lineas.Any(l => l.PresentacionId == x.PresentacionId)))
        {
            throw new ArgumentException(
                "Hay descuentos asociados a presentaciones que no están en la venta.");
        }

        if (!puedeAplicarDescuentos &&
            descuentos.Any(x => x.DescuentoUnitario > 0))
        {
            throw new UnauthorizedAccessException(
                "Solo el propietario o administrador puede autorizar descuentos.");
        }

        var venta = new Venta(
            command.PerfumeriaId,
            command.UsuarioId);

        var presentacionIds = lineas
            .Select(x => x.PresentacionId)
            .Distinct()
            .OrderBy(x => x)
            .ToArray();

        await _unitOfWork.EjecutarEnTransaccionAsync(
            async ct =>
            {
                // Primero bloqueamos el inventario de productos completos.
                await _inventarioRepository.BloquearInventariosProductoAsync(
                    presentacionIds,
                    ct);

                // Después bloqueamos el inventario de decants.
                // El orden se mantiene fijo para reducir el riesgo de deadlocks.
                await _inventarioRepository.BloquearInventariosDecantAsync(
                    presentacionIds,
                    ct);

                // Solo después de obtener los bloqueos consultamos
                // las existencias y registramos las salidas.
                foreach (var linea in lineas)
                {
                    var inventarioCompleto =
                        await _inventarioRepository.ObtenerPorPresentacionAsync(
                            command.PerfumeriaId,
                            linea.PresentacionId,
                            ct);

                    var inventarioDecant =
                        inventarioCompleto is null
                            ? await _inventarioRepository.ObtenerDecantPorPresentacionAsync(
                                command.PerfumeriaId,
                                linea.PresentacionId,
                                ct)
                            : null;

                    if (inventarioCompleto is null &&
                        inventarioDecant is null)
                    {
                        throw new InvalidOperationException(
                            $"No se encontró inventario para la presentación {linea.PresentacionId}.");
                    }

                    var presentacion = inventarioCompleto?.Presentacion
                        ?? inventarioDecant!.Presentacion;

                    var producto = presentacion.Producto;

                    if (!presentacion.Activa || !producto.Activo)
                    {
                        throw new InvalidOperationException(
                            "No se puede vender un producto o presentación inactiva.");
                    }

                    var descuento = descuentos
                        .FirstOrDefault(x =>
                            x.PresentacionId == linea.PresentacionId)
                        ?.DescuentoUnitario ?? 0m;

                    if (descuento > presentacion.PrecioVenta)
                    {
                        throw new ArgumentException(
                            $"El descuento de la presentación {linea.PresentacionId} supera su precio.");
                    }

                    if (descuento > 0 && !puedeAplicarDescuentos)
                    {
                        throw new UnauthorizedAccessException(
                            "Solo el propietario o administrador puede autorizar descuentos.");
                    }

                    var motivo = $"Venta {venta.Id}";

                    if (inventarioCompleto is not null)
                    {
                        inventarioCompleto.RegistrarSalida(
                            linea.Cantidad,
                            motivo,
                            command.UsuarioId);
                    }
                    else
                    {
                        inventarioDecant!.RegistrarSalida(
                            linea.Cantidad,
                            motivo,
                            command.UsuarioId);
                    }

                    venta.AgregarDetalle(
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
                        descuento);
                }

                _ventaRepository.Agregar(venta);

                await Task.CompletedTask;
            },
            cancellationToken);

        return venta;
    }
}
