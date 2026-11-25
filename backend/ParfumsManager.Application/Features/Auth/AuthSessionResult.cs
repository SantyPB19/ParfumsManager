
namespace ParfumsManager.Application.Features.Auth;

public sealed record AuthSessionResult(
    Guid UsuarioId,
    string NombreCompleto,
    string Correo,
    string AccessToken,
    DateTimeOffset ExpiraEn);
