
namespace ParfumsManager.Application.Features.Inventario.Queries.ObtenerBotellasAbiertas;

public sealed record ObtenerBotellasAbiertasQuery(
    Guid PerfumeriaId,
    Guid UsuarioSolicitanteId
);
