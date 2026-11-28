namespace ParfumsManager.Application.Features.Inventario.Commands.RegistrarEntrada;

public sealed record RegistrarEntradaCommand(
    Guid PerfumeriaId,
    Guid PresentacionId,
    Guid UsuarioSolicitanteId,
    int Cantidad,
    string Motivo
);