
using ParfumsManager.Application.Abstractions.Authentication;

namespace ParfumsManager.Application.Features.Auth.Queries.ObtenerPerfil;

public sealed class ObtenerPerfilHandler
{
    private readonly IIdentityService _identityService;

    public ObtenerPerfilHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<IdentityUserResult?> HandleAsync(
        ObtenerPerfilQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.UsuarioId == Guid.Empty)
        {
            throw new ArgumentException(
                "El identificador del usuario no es válido.");
        }

        return await _identityService.ObtenerUsuarioActivoAsync(
            query.UsuarioId,
            cancellationToken);
    }
}
