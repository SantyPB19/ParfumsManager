using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public sealed class ProductoRepository : IProductoRepository
{
    private readonly AppDbContext _context;

    public ProductoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> UsuarioPuedeConsultarCatalogoAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || usuarioId == Guid.Empty)
            return Task.FromResult(false);

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(m =>
                m.PerfumeriaId == perfumeriaId &&
                m.UsuarioId == usuarioId &&
                m.Estado == EstadoMembresia.Activa &&
                m.Perfumeria.Activa &&
                (
                    m.Rol == RolPerfumeria.Propietario ||
                    m.Rol == RolPerfumeria.Administrador ||
                    m.Rol == RolPerfumeria.Vendedor ||
                    m.Rol == RolPerfumeria.Consulta
                ),
                cancellationToken);
    }

    public Task<bool> UsuarioPuedeGestionarCatalogoAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || usuarioId == Guid.Empty)
            return Task.FromResult(false);

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(m =>
                m.PerfumeriaId == perfumeriaId &&
                m.UsuarioId == usuarioId &&
                m.Estado == EstadoMembresia.Activa &&
                m.Perfumeria.Activa &&
                (
                    m.Rol == RolPerfumeria.Propietario ||
                    m.Rol == RolPerfumeria.Administrador
                ),
                cancellationToken);
    }

    public Task<bool> UsuarioPuedePrepararDecantsAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || usuarioId == Guid.Empty)
            return Task.FromResult(false);

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(m =>
                m.PerfumeriaId == perfumeriaId &&
                m.UsuarioId == usuarioId &&
                m.Estado == EstadoMembresia.Activa &&
                m.Perfumeria.Activa &&
                (
                    m.Rol == RolPerfumeria.Propietario ||
                    m.Rol == RolPerfumeria.Administrador ||
                    m.Rol == RolPerfumeria.Vendedor
                ),
                cancellationToken);
    }

    public async Task<IReadOnlyList<ProductoCatalogoDto>> ObtenerCatalogoAsync(
        Guid perfumeriaId,
        string? busqueda = null,
        TipoPerfume? tipo = null,
        string? familiaOlfativa = null,
        bool incluirInactivos = false,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.",
                nameof(perfumeriaId));

        if (tipo.HasValue && !Enum.IsDefined(tipo.Value))
            throw new ArgumentException(
                "El tipo de perfume no es válido.",
                nameof(tipo));

        var consulta = _context.Productos
            .AsNoTracking()
            .AsQueryable()
            .Where(p => p.PerfumeriaId == perfumeriaId);

        if (!incluirInactivos)
            consulta = consulta.Where(p => p.Activo);

        if (tipo.HasValue)
            consulta = consulta.Where(p => p.Tipo == tipo.Value);

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var termino = busqueda.Trim().ToLower();

            consulta = consulta.Where(p =>
                p.Nombre.ToLower().Contains(termino) ||
                p.Marca.ToLower().Contains(termino));
        }

        if (!string.IsNullOrWhiteSpace(familiaOlfativa))
        {
            var familia = familiaOlfativa.Trim().ToLower();

            consulta = consulta.Where(p =>
                p.FamiliaOlfativa != null &&
                p.FamiliaOlfativa.ToLower().Contains(familia));
        }

        var productos = await consulta
            .Include(p => p.NotasOlfativas)
            .Include(p => p.Presentaciones)
            .OrderBy(p => p.Marca)
            .ThenBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

        return productos
            .Select(MapearProducto)
            .ToList();
    }

    public Task<Producto?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid productoId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || productoId == Guid.Empty)
            return Task.FromResult<Producto?>(null);

        return _context.Productos
            .Include(p => p.NotasOlfativas)
            .Include(p => p.Presentaciones)
            .FirstOrDefaultAsync(
                p =>
                    p.PerfumeriaId == perfumeriaId &&
                    p.Id == productoId,
                cancellationToken);
    }

    public Task<bool> ExisteNombreAsync(
        Guid perfumeriaId,
        string marca,
        string nombre,
        Guid? excluirProductoId = null,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.",
                nameof(perfumeriaId));

        if (string.IsNullOrWhiteSpace(marca))
            throw new ArgumentException(
                "La marca es obligatoria.",
                nameof(marca));

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException(
                "El nombre del producto es obligatorio.",
                nameof(nombre));

        var marcaNormalizada = marca.Trim().ToLower();
        var nombreNormalizado = nombre.Trim().ToLower();

        var consulta = _context.Productos
            .AsNoTracking()
            .Where(p =>
                p.PerfumeriaId == perfumeriaId &&
                p.Marca.ToLower() == marcaNormalizada &&
                p.Nombre.ToLower() == nombreNormalizado);

        if (excluirProductoId.HasValue)
        {
            consulta = consulta.Where(
                p => p.Id != excluirProductoId.Value);
        }

        return consulta.AnyAsync(cancellationToken);
    }

    public void Agregar(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        _context.Productos.Add(producto);
    }

    private static ProductoCatalogoDto MapearProducto(
        Producto producto)
    {
        var notas = producto.NotasOlfativas
            .Select(n => new ProductoNotaOlfativaDto(
                n.Id,
                n.Nombre,
                n.Etapa))
            .ToList();

        var presentaciones = producto.Presentaciones
            .Select(p => new ProductoPresentacionDto(
                p.Id,
                p.Tipo,
                p.VolumenMl,
                p.PrecioVenta,
                p.Activa))
            .ToList();

        return new ProductoCatalogoDto(
            producto.Id,
            producto.Marca,
            producto.Nombre,
            producto.Tipo,
            producto.Concentracion,
            producto.Descripcion,
            producto.FamiliaOlfativa,
            producto.Activo,
            producto.FechaCreacion,
            producto.FechaActualizacion,
            notas,
            presentaciones);
    }
}