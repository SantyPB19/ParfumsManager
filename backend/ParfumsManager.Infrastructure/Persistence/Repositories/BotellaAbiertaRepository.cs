using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public sealed class BotellaAbiertaRepository : IBotellaAbiertaRepository
{
    private readonly AppDbContext _context;

    public BotellaAbiertaRepository(AppDbContext context)
    {
        _context = context;
    }

    public void Agregar(BotellaAbierta botella)
    {
        ArgumentNullException.ThrowIfNull(botella);

        _context.BotellasAbiertas.Add(botella);
    }

    public async Task<IReadOnlyList<BotellaAbierta>> ObtenerPorPerfumeriaAsync(
        Guid perfumeriaId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.",
                nameof(perfumeriaId));
        }

        return await _context.BotellasAbiertas
            .AsNoTracking()
            .Where(b => b.PerfumeriaId == perfumeriaId)
            .Include(b => b.PresentacionOrigen)
                .ThenInclude(p => p.Producto)
            .OrderByDescending(b => b.FechaApertura)
            .ToListAsync(cancellationToken);
    }

    public async Task<BotellaAbierta?> ObtenerPorIdConHistorialAsync(
        Guid perfumeriaId,
        Guid botellaAbiertaId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.",
                nameof(perfumeriaId));
        }

        if (botellaAbiertaId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador de la botella es obligatorio.",
                nameof(botellaAbiertaId));
        }

        return await _context.BotellasAbiertas
            .AsNoTracking()
            .Where(b =>
                b.Id == botellaAbiertaId &&
                b.PerfumeriaId == perfumeriaId)
            .Include(b => b.PresentacionOrigen)
                .ThenInclude(p => p.Producto)
            .Include(b => b.Preparaciones)
            .Include(b => b.Ajustes)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task BloquearDisponiblesPorProductoAsync(
        Guid perfumeriaId,
        Guid productoId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            productoId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería y producto son obligatorios.");
        }

        await _context.BotellasAbiertas
            .FromSqlInterpolated($"""
                SELECT *
                FROM botellas_abiertas
                WHERE perfumeria_id = {perfumeriaId}
                  AND producto_id = {productoId}
                  AND estado = 'Disponible'
                  AND volumen_disponible_ml > 0
                ORDER BY id
                FOR UPDATE
                """)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BotellaAbierta>> ObtenerDisponiblesPorProductoAsync(
        Guid perfumeriaId,
        Guid productoId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            productoId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería y producto son obligatorios.");
        }

        return await _context.BotellasAbiertas
            .Where(b =>
                b.PerfumeriaId == perfumeriaId &&
                b.ProductoId == productoId &&
                b.Estado == EstadoBotellaAbierta.Disponible &&
                b.VolumenDisponibleMl > 0)
            .Include(b => b.PresentacionOrigen)
                .ThenInclude(p => p.Producto)
            .OrderBy(b => b.VolumenDisponibleMl)
            .ThenBy(b => b.FechaApertura)
            .ToListAsync(cancellationToken);
    }
}