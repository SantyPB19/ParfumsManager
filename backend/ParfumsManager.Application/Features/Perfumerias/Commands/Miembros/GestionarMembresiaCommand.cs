using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Miembros;

public sealed record GestionarMembresiaCommand(
    Guid PerfumeriaId,
    Guid UsuarioObjetivoId,
    Guid UsuarioSolicitanteId,
    AccionGestionMembresia Accion,
    RolPerfumeria? NuevoRol = null);