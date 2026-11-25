
namespace ParfumsManager.Application.Features.Auth.Commands.RegistrarUsuario;

public sealed record RegistrarUsuarioCommand(
    string NombreCompleto,
    string Correo,
    string Password);
