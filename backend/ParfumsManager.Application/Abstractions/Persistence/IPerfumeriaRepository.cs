
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IPerfumeriaRepository
{
    Task<bool> ExisteSlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PerfumeriaMembresiaDto>> ObtenerPorUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MiembroPerfumeriaDto>> ObtenerMiembrosAsync(
        Guid perfumeriaId,
        CancellationToken cancellationToken = default);

    Task<bool> UsuarioPuedeGestionarMiembrosAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<bool> UsuarioPuedeGestionarMembresiaAsync(
        Guid perfumeriaId,
        Guid usuarioSolicitanteId,
        Guid usuarioObjetivoId,
        RolPerfumeria? nuevoRol = null,
        CancellationToken cancellationToken = default);

    Task<PerfumeriaUsuario?> ObtenerMembresiaAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    void Agregar(Perfumeria perfumeria);
}
