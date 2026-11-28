
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Ventas.Queries.ObtenerHistorialVentas;

public sealed class ObtenerHistorialVentasHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IVentaRepository _ventaRepository;

    public ObtenerHistorialVentasHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IVentaRepository ventaRepository)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _ventaRepository = ventaRepository;
    }

    public async Task<IReadOnlyList<VentaHistorialDto>> EjecutarAsync(
        ObtenerHistorialVentasQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.PerfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (query.UsuarioId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio.");

        if (query.Desde.HasValue &&
            query.Hasta.HasValue &&
            query.Desde.Value > query.Hasta.Value)
        {
            throw new ArgumentException(
                "La fecha inicial no puede ser posterior a la fecha final.");
        }

        var membresia = await _perfumeriaRepository.ObtenerMembresiaAsync(
            query.PerfumeriaId,
            query.UsuarioId,
            cancellationToken);

        if (membresia is null ||
            membresia.Estado != EstadoMembresia.Activa ||
            !membresia.Perfumeria.Activa)
        {
            throw new UnauthorizedAccessException(
                "No existe una membresía activa en una perfumería activa.");
        }

        if (membresia.Rol is not RolPerfumeria.Propietario
            and not RolPerfumeria.Administrador
            and not RolPerfumeria.Vendedor
            and not RolPerfumeria.Consulta)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene permisos para consultar el historial de ventas.");
        }

        var ventas = await _ventaRepository.ObtenerHistorialAsync(
            query.PerfumeriaId,
            query.Desde,
            query.Hasta);

        return ventas.Select(v => new VentaHistorialDto(
            v.Id,
            v.PerfumeriaId,
            v.UsuarioId,
            v.FechaVenta,
            v.Subtotal,
            v.DescuentoTotal,
            v.Total,
            v.Detalles.Select(d => new VentaHistorialDetalleDto(
                d.Id,
                d.ProductoId,
                d.PresentacionId,
                d.Marca,
                d.NombreProducto,
                d.TipoPerfume,
                d.Concentracion,
                d.TipoPresentacion,
                d.VolumenMl,
                d.Cantidad,
                d.PrecioUnitario,
                d.DescuentoUnitario,
                d.Subtotal,
                d.Total)).ToList()
        )).ToList();
    }
}
