
using ParfumsManager.Application.Abstractions.Persistence;

namespace ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMiembrosPerfumeria;

public sealed class ObtenerMiembrosPerfumeriaHandler
{
    private readonly IPerfumeriaRepository _perfumerias;

    public ObtenerMiembrosPerfumeriaHandler(
        IPerfumeriaRepository perfumerias)
    {
        _perfumerias = perfumerias;
    }

    public async Task<IReadOnlyList<MiembroPerfumeriaDto>> HandleAsync(
        ObtenerMiembrosPerfumeriaQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.PerfumeriaId == Guid.Empty ||
            query.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería y usuario son obligatorios.");
        }

        var autorizado = await _perfumerias.UsuarioPuedeGestionarMiembrosAsync(
            query.PerfumeriaId,
            query.UsuarioSolicitanteId,
            cancellationToken);

        if (!autorizado)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para consultar los miembros de esta perfumería.");
        }

        return await _perfumerias.ObtenerMiembrosAsync(
            query.PerfumeriaId,
            cancellationToken);
    }
}
