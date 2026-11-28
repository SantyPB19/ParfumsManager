namespace ParfumsManager.Application.Features.Inventario.Commands.PrepararDecant;

public sealed record PrepararDecantCommand(
    Guid PerfumeriaId,
    Guid PresentacionDecantId,
    int Unidades,
    Guid UsuarioSolicitanteId,
    Guid? BotellaAbiertaId = null);