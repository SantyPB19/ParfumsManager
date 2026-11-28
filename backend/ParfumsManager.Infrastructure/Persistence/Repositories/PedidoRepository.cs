using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly AppDbContext _context;

    public PedidoRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Agregar(Pedido pedido)
    {
        ArgumentNullException.ThrowIfNull(pedido);

        _context.Pedidos.Add(pedido);
    }

    public async Task<Pedido?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || pedidoId == Guid.Empty)
            return null;

        return await _context.Pedidos
            .Include(p => p.Detalles)
            .Include(p => p.Entrega)
            .Where(p =>
                p.PerfumeriaId == perfumeriaId &&
                p.Id == pedidoId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Pedido?> ObtenerPorIdConBloqueoAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || pedidoId == Guid.Empty)
            return null;

        return await _context.Pedidos
            .FromSqlInterpolated($"""
                SELECT *
                FROM pedidos
                WHERE perfumeria_id = {perfumeriaId}
                  AND id = {pedidoId}
                FOR UPDATE
                """)
            .Include(p => p.Detalles)
            .Include(p => p.Entrega)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Pedido>> ObtenerPedidosAsync(
        Guid perfumeriaId,
        EstadoPedido? estado = null,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.",
                nameof(perfumeriaId));

        var consulta = _context.Pedidos
            .Include(p => p.Detalles)
            .Include(p => p.Entrega)
            .Where(p => p.PerfumeriaId == perfumeriaId);

        if (estado.HasValue)
        {
            consulta = consulta.Where(p => p.Estado == estado.Value);
        }

        return await consulta
            .OrderByDescending(p => p.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExisteNumeroPedidoAsync(
        Guid perfumeriaId,
        string numeroPedido,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            return Task.FromResult(false);

        if (string.IsNullOrWhiteSpace(numeroPedido))
            return Task.FromResult(false);

        return _context.Pedidos
            .AsNoTracking()
            .AnyAsync(
                p =>
                    p.PerfumeriaId == perfumeriaId &&
                    p.NumeroPedido == numeroPedido.Trim(),
                cancellationToken);
    }
}