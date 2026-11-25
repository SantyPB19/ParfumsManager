
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Authentication;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Identity.Services;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IdentityOperationResult> RegistrarAsync(
        string nombreCompleto,
        string correo,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var usuario = new ApplicationUser
        {
            NombreCompleto = nombreCompleto,
            Email = correo,
            UserName = correo,
            Activo = true
        };

        var resultado = await _userManager.CreateAsync(usuario, password);

        if (!resultado.Succeeded)
        {
            return new IdentityOperationResult(
                false,
                null,
                resultado.Errors.Select(error => error.Description).ToArray());
        }

        var usuarioResultado = MapearUsuario(usuario);

        return new IdentityOperationResult(
            true,
            usuarioResultado,
            Array.Empty<string>());
    }

    public async Task<IdentityUserResult?> ValidarCredencialesAsync(
        string correo,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var usuario = await _userManager.FindByEmailAsync(correo);

        if (usuario is null || !usuario.Activo)
            return null;

        var passwordValido = await _userManager.CheckPasswordAsync(
            usuario,
            password);

        if (!passwordValido)
            return null;

        return MapearUsuario(usuario);
    }

    public async Task<IdentityUserResult?> ObtenerUsuarioActivoAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var usuario = await _userManager.FindByIdAsync(
            usuarioId.ToString());

        if (usuario is null || !usuario.Activo)
            return null;

        return MapearUsuario(usuario);
    }

    private static IdentityUserResult MapearUsuario(
        ApplicationUser usuario)
    {
        return new IdentityUserResult(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Email ?? string.Empty);
    }
}
