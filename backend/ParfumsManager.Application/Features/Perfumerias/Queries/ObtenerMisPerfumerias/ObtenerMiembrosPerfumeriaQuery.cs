
namespace ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMiembrosPerfumeria;

public sealed record ObtenerMiembrosPerfumeriaQuery(
    Guid PerfumeriaId,
    Guid UsuarioSolicitanteId
);
