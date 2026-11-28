using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;

public interface IBotellaAbiertaRepository
{
    void Agregar(BotellaAbierta botella);

    Task<IReadOnlyList<BotellaAbierta>> ObtenerPorPerfumeriaAsync(
        Guid perfumeriaId,
        CancellationToken cancellationToken = default);

    Task<BotellaAbierta?> ObtenerPorIdConHistorialAsync(
        Guid perfumeriaId,
        Guid botellaAbiertaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BotellaAbierta>> ObtenerDisponiblesPorProductoAsync(
        Guid perfumeriaId,
        Guid productoId,
        CancellationToken cancellationToken = default);

    Task BloquearDisponiblesPorProductoAsync(
        Guid perfumeriaId,
        Guid productoId,
        CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
}