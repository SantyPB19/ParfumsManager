namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerMovimientos;

public sealed record ObtenerMovimientosQuery(
    Guid PerfumeriaId,
    Guid PresentacionId,
    Guid UsuarioSolicitanteId
);