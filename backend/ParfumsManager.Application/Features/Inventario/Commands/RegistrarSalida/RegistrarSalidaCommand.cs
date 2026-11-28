namespace ParfumsManager.Application.Features.Inventario.Commands.RegistrarSalida;

public sealed record RegistrarSalidaCommand(
    Guid PerfumeriaId,
    Guid PresentacionId,
    Guid UsuarioSolicitanteId,
    int Cantidad,
    string Motivo
);