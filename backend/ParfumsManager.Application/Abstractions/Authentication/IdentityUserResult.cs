
namespace ParfumsManager.Application.Abstractions.Authentication;

public sealed record IdentityUserResult(
    Guid Id,
    string NombreCompleto,
    string Correo);
