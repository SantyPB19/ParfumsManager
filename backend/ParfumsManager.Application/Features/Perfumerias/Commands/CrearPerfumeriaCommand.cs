namespace ParfumsManager.Application.Features.Perfumerias.Commands;

public sealed record CrearPerfumeriaCommand(
    string NombreComercial,
    string Slug,
    Guid UsuarioPropietarioId);