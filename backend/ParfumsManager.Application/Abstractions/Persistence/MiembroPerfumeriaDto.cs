
namespace ParfumsManager.Application.Abstractions.Persistence;

public sealed record MiembroPerfumeriaDto(
    Guid UsuarioId,
    string NombreCompleto,
    string Correo,
    string Rol,
    bool EsPropietario,
    string Estado,
    DateTimeOffset FechaIngreso,
    DateTimeOffset? FechaActivacion
);
