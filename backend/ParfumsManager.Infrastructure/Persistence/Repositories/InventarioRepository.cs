using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public sealed class InventarioRepository : IInventarioRepository
{
    private readonly AppDbContext _context;

    public InventarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<InventarioPresentacionDto>> ObtenerInventarioAsync(
        Guid perfumeriaId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.",
                nameof(perfumeriaId));
        }

        var inventarios = await _context.InventariosProductos
            .AsNoTracking()
            .Where(i =>
                i.Presentacion.Tipo == TipoPresentacion.FrascoCompleto &&
                i.Presentacion.Activa &&
                i.Presentacion.Producto.Activo &&
                i.Presentacion.Producto.PerfumeriaId == perfumeriaId)
            .Include(i => i.Presentacion)
                .ThenInclude(p => p.Producto)
            .OrderBy(i => i.Presentacion.Producto.Marca)
            .ThenBy(i => i.Presentacion.Producto.Nombre)
            .ThenBy(i => i.Presentacion.VolumenMl)
            .ToListAsync(cancellationToken);

        return inventarios
            .Select(MapearInventario)
            .ToList();
    }

    public Task<InventarioProducto?> ObtenerPorPresentacionAsync(
        Guid perfumeriaId,
        Guid presentacionId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            presentacionId == Guid.Empty)
        {
            return Task.FromResult<InventarioProducto?>(null);
        }

        return _context.InventariosProductos
            .Include(i => i.Presentacion)
                .ThenInclude(p => p.Producto)
            .Include(i => i.Movimientos)
            .FirstOrDefaultAsync(
                i =>
                    i.PresentacionId == presentacionId &&
                    i.Presentacion.Tipo == TipoPresentacion.FrascoCompleto &&
                    i.Presentacion.Producto.PerfumeriaId == perfumeriaId,
                cancellationToken);
    }

    public Task<InventarioDecant?> ObtenerDecantPorPresentacionAsync(
        Guid perfumeriaId,
        Guid presentacionDecantId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            presentacionDecantId == Guid.Empty)
        {
            return Task.FromResult<InventarioDecant?>(null);
        }

        return _context.InventariosDecants
            .Include(i => i.Presentacion)
                .ThenInclude(p => p.Producto)
            .Include(i => i.Movimientos)
            .FirstOrDefaultAsync(
                i =>
                    i.PresentacionId == presentacionDecantId &&
                    i.Presentacion.Tipo == TipoPresentacion.Decant &&
                    i.Presentacion.Activa &&
                    i.Presentacion.Producto.Activo &&
                    i.Presentacion.Producto.PerfumeriaId == perfumeriaId,
                cancellationToken);
    }

    public async Task BloquearInventariosProductoAsync(
        IReadOnlyCollection<Guid> presentacionIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(presentacionIds);

        var ids = ObtenerIdsOrdenados(presentacionIds);

        if (ids.Length == 0)
            return;

        await _context.InventariosProductos
            .FromSqlInterpolated($"""
                SELECT *
                FROM inventarios_productos
                WHERE presentacion_id = ANY ({ids})
                ORDER BY presentacion_id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }

    public async Task BloquearInventariosDecantAsync(
        IReadOnlyCollection<Guid> presentacionIds,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(presentacionIds);

        var ids = ObtenerIdsOrdenados(presentacionIds);

        if (ids.Length == 0)
            return;

        await _context.InventariosDecants
            .FromSqlInterpolated($"""
                SELECT *
                FROM inventarios_decants
                WHERE presentacion_id = ANY ({ids})
                ORDER BY presentacion_id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }

    private static Guid[] ObtenerIdsOrdenados(
        IReadOnlyCollection<Guid> presentacionIds)
    {
        if (presentacionIds.Any(id => id == Guid.Empty))
        {
            throw new ArgumentException(
                "Los identificadores de presentación no pueden estar vacíos.",
                nameof(presentacionIds));
        }

        return presentacionIds
            .Distinct()
            .OrderBy(id => id)
            .ToArray();
    }

    private static InventarioPresentacionDto MapearInventario(
        InventarioProducto inventario)
    {
        var presentacion = inventario.Presentacion;
        var producto = presentacion.Producto;

        return new InventarioPresentacionDto(
            inventario.Id,
            presentacion.Id,
            producto.Id,
            producto.Marca,
            producto.Nombre,
            producto.Tipo,
            presentacion.Tipo,
            presentacion.VolumenMl,
            presentacion.PrecioVenta,
            inventario.UnidadesDisponibles,
            inventario.FechaCreacion,
            inventario.FechaActualizacion);
    }
}
