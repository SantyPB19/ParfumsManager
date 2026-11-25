using ParfumsManager.Application.Abstractions.Persistence;

namespace ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMisPerfumerias;

public sealed class ObtenerMisPerfumeriasHandler
{
    private readonly IPerfumeriaRepository _perfumerias;

    public ObtenerMisPerfumeriasHandler(
        IPerfumeriaRepository perfumerias)
    {
        _perfumerias = perfumerias;
    }

    public async Task<IReadOnlyList<PerfumeriaMembresiaDto>> HandleAsync(
        ObtenerMisPerfumeriasQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.UsuarioId == Guid.Empty)
            throw new ArgumentException(
                "El identificador del usuario es obligatorio.");

        return await _perfumerias.ObtenerPorUsuarioAsync(
            query.UsuarioId,
            cancellationToken);
    }
}
