using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public class VentaRepository : IVentaRepository
{
    private readonly AppDbContext _context;

    public VentaRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Agregar(Venta venta)
    {
        _context.Ventas.Add(venta);
    }

    public async Task<Venta?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid ventaId)
    {
        return await _context.Ventas
            .AsNoTracking()
            .Include(v => v.Detalles)
            .Where(v => v.PerfumeriaId == perfumeriaId)
            .FirstOrDefaultAsync(v => v.Id == ventaId);
    }

    public async Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(
        Guid perfumeriaId,
        DateTime? desde = null,
        DateTime? hasta = null)
    {
        var consulta = _context.Ventas
            .AsNoTracking()
            .Include(v => v.Detalles)
            .Where(v => v.PerfumeriaId == perfumeriaId);

        if (desde.HasValue)
        {
            consulta = consulta.Where(v => v.FechaVenta >= desde.Value);
        }

        if (hasta.HasValue)
        {
            consulta = consulta.Where(v => v.FechaVenta <= hasta.Value);
        }

        return await consulta
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync();
    }
}