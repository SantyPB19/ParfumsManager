
namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed record RechazarInvitacionCommand(
    string Token,
    Guid UsuarioId);
