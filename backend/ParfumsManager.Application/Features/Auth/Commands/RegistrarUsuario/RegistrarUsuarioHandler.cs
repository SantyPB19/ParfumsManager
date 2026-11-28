using ParfumsManager.Application.Abstractions.Authentication;
using ParfumsManager.Application.Features.Auth;

namespace ParfumsManager.Application.Features.Auth.Commands.RegistrarUsuario;

public sealed class RegistrarUsuarioHandler
{
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegistrarUsuarioHandler(
        IIdentityService identityService,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _identityService = identityService;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthSessionResult> HandleAsync(
        RegistrarUsuarioCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.NombreCompleto))
            throw new ArgumentException("El nombre es obligatorio.");

        var nombre = command.NombreCompleto.Trim();

        if (nombre.Length < 2 || nombre.Length > 160)
        {
            throw new ArgumentException(
                "El nombre debe tener entre 2 y 160 caracteres.");
        }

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

        var resultado = await _identityService.RegistrarAsync(
            nombre,
            correo,
            command.Password,
            cancellationToken);

        if (!resultado.Succeeded || resultado.User is null)
        {
            throw new InvalidOperationException(
                string.Join("; ", resultado.Errors));
        }

        var token = _jwtTokenGenerator.GenerarToken(resultado.User);

        return new AuthSessionResult(
            resultado.User.Id,
            resultado.User.NombreCompleto,
            resultado.User.Correo,
            token,
            DateTimeOffset.UtcNow.AddMinutes(30));
    }
}