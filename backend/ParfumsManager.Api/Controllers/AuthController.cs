
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Api.Contracts.Auth;
using ParfumsManager.Application.Features.Auth.Commands.IniciarSesion;
using ParfumsManager.Application.Features.Auth.Commands.RegistrarUsuario;
using ParfumsManager.Application.Features.Auth.Queries.ObtenerPerfil;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly RegistrarUsuarioHandler _registrarHandler;
    private readonly IniciarSesionHandler _iniciarSesionHandler;
    private readonly ObtenerPerfilHandler _perfilHandler;

    public AuthController(
        RegistrarUsuarioHandler registrarHandler,
        IniciarSesionHandler iniciarSesionHandler,
        ObtenerPerfilHandler perfilHandler)
    {
        _registrarHandler = registrarHandler;
        _iniciarSesionHandler = iniciarSesionHandler;
        _perfilHandler = perfilHandler;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _registrarHandler.HandleAsync(
                new RegistrarUsuarioCommand(
                    request.NombreCompleto,
                    request.Correo,
                    request.Password),
                cancellationToken);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> IniciarSesion(
        [FromBody] IniciarSesionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var resultado = await _iniciarSesionHandler.HandleAsync(
                new IniciarSesionCommand(
                    request.Correo,
                    request.Password),
                cancellationToken);

            return Ok(resultado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new
            {
                mensaje = "Correo electrónico o contraseña incorrectos."
            });
        }
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> ObtenerPerfil(
        CancellationToken cancellationToken)
    {
        var identificador = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(identificador, out var usuarioId))
            return Unauthorized();

        var perfil = await _perfilHandler.HandleAsync(
            new ObtenerPerfilQuery(usuarioId),
            cancellationToken);

        if (perfil is null)
        {
            return NotFound(new
            {
                mensaje = "Usuario no encontrado."
            });
        }

        return Ok(perfil);
    }
}

