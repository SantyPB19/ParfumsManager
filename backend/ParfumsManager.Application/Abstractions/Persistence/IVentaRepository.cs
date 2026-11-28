using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IVentaRepository
{
    void Agregar(Venta venta);

    Task<Venta?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid ventaId);

    Task<IReadOnlyList<Venta>> ObtenerHistorialAsync(
        Guid perfumeriaId,
        DateTime? desde = null,
        DateTime? hasta = null);
}