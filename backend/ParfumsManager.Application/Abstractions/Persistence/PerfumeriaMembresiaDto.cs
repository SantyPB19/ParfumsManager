
namespace ParfumsManager.Application.Abstractions.Persistence;

public sealed record PerfumeriaMembresiaDto(
    Guid Id,
    string NombreComercial,
    string Slug,
    string Rol,
    bool EsPropietario,
    string Estado,
    DateTimeOffset FechaIngreso
);
