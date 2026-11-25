
namespace ParfumsManager.Application.Abstractions.Authentication;

public interface IIdentityService
{
    Task<IdentityOperationResult> RegistrarAsync(
        string nombreCompleto,
        string correo,
        string password,
        CancellationToken cancellationToken = default);

    Task<IdentityUserResult?> ValidarCredencialesAsync(
        string correo,
        string password,
        CancellationToken cancellationToken = default);

    Task<IdentityUserResult?> ObtenerUsuarioActivoAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default);
}
