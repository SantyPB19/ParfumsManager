
namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed record CancelarInvitacionCommand(
    Guid PerfumeriaId,
    Guid InvitacionId,
    Guid UsuarioSolicitanteId);
