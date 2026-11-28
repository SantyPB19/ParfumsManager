
namespace ParfumsManager.Application.Features.Inventario.Commands.AbrirBotella;

public sealed record AbrirBotellaCommand(
    Guid PerfumeriaId,
    Guid PresentacionId,
    Guid UsuarioSolicitanteId);
