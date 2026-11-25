
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IInvitacionPerfumeriaRepository
{
    Task<bool> UsuarioPuedeInvitarAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        RolPerfumeria rolSolicitado,
        CancellationToken cancellationToken = default);

    Task<bool> UsuarioPuedeCancelarInvitacionAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteMembresiaPorCorreoAsync(
        Guid perfumeriaId,
        string correoNormalizado,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteMembresiaAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteInvitacionPendienteAsync(
        Guid perfumeriaId,
        string correoNormalizado,
        CancellationToken cancellationToken = default);

    Task<string?> ObtenerCorreoUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<InvitacionPerfumeria?> ObtenerPorTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task<InvitacionPerfumeria?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid invitacionId,
        CancellationToken cancellationToken = default);

    Task<bool> UsuarioTieneMembresiaActivaAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    void Agregar(InvitacionPerfumeria invitacion);

    void AgregarMembresia(PerfumeriaUsuario membresia);
}
