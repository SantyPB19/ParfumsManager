
namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed record AceptarInvitacionCommand(
    string Token,
    Guid UsuarioId);
