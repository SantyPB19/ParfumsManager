
using ParfumsManager.Application.Abstractions.Authentication;

namespace ParfumsManager.Application.Features.Auth.Commands.IniciarSesion;

public sealed class IniciarSesionHandler
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public IniciarSesionHandler(
        IIdentityService identityService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthSessionResult> HandleAsync(
        IniciarSesionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Correo))
        {
            throw new ArgumentException(
                "El correo electrónico es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(command.Password))
        {
            throw new ArgumentException(
                "La contraseña es obligatoria.");
        }

        var correo = command.Correo.Trim().ToLowerInvariant();

        var usuario = await _identityService.ValidarCredencialesAsync(
            correo,
            command.Password,
            cancellationToken);

        if (usuario is null)
        {
            throw new UnauthorizedAccessException(
                "Correo electrónico o contraseña incorrectos.");
        }

        var token = _jwtTokenGenerator.GenerarToken(usuario);

        return new AuthSessionResult(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Correo,
            token,
            DateTimeOffset.UtcNow.AddMinutes(60));
    }
}
