namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerHistorialBotellaAbierta;

public sealed record ObtenerHistorialBotellaAbiertaQuery(
    Guid PerfumeriaId,
    Guid BotellaAbiertaId,
    Guid UsuarioSolicitanteId);