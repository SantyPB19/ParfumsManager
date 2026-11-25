
using ParfumsManager.Application.Abstractions.Authentication;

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

        if (command.NombreCompleto.Trim().Length > 160)
            throw new ArgumentException("El nombre no puede superar 160 caracteres.");

        if (string.IsNullOrWhiteSpace(command.Correo))
            throw new ArgumentException("El correo electrónico es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Password))
            throw new ArgumentException("La contraseña es obligatoria.");

        var nombre = command.NombreCompleto.Trim();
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
