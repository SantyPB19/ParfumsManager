namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerInventario;

public sealed record ObtenerInventarioQuery(
    Guid PerfumeriaId,
    Guid UsuarioSolicitanteId
);