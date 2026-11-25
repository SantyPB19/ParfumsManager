
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed record CrearInvitacionCommand(
    Guid PerfumeriaId,
    Guid UsuarioInvitadorId,
    string Correo,
    RolPerfumeria Rol);
