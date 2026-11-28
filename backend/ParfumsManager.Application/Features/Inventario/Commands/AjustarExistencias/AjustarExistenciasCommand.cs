namespace ParfumsManager.Application.Features.Inventario.Commands.AjustarExistencias;

public sealed record AjustarExistenciasCommand(
    Guid PerfumeriaId,
    Guid PresentacionId,
    Guid UsuarioSolicitanteId,
    int UnidadesNuevas,
    string Motivo
);