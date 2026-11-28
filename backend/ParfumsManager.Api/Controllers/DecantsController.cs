using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ParfumsManager.Application.Features.Inventario.Commands.PrepararDecant;

namespace ParfumsManager.Api.Controllers;

[ApiController]
[Route("api/perfumerias/{perfumeriaId:guid}/decants")]
[Authorize]
public class DecantsController : ControllerBase
{
    private readonly PrepararDecantHandler _prepararDecantHandler;

    public DecantsController(
        PrepararDecantHandler prepararDecantHandler)
    {
        _prepararDecantHandler = prepararDecantHandler;
    }

    private Guid ObtenerUsuarioAutenticado()
    {
        var identificadorUsuario =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(identificadorUsuario, out var usuarioId))
        {
            throw new UnauthorizedAccessException(
                "No se pudo identificar al usuario autenticado.");
        }

        return usuarioId;
    }

    // POST: api/perfumerias/{perfumeriaId}/decants/preparaciones
    [HttpPost("preparaciones")]
    public async Task<IActionResult> PrepararDecant(
        Guid perfumeriaId,
        [FromBody] PrepararDecantRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var usuarioId = ObtenerUsuarioAutenticado();

            var resultado = await _prepararDecantHandler.HandleAsync(
                new PrepararDecantCommand(
                    perfumeriaId,
                    request.PresentacionDecantId,
                    request.Unidades,
                    usuarioId,
                    request.BotellaAbiertaId),
                cancellationToken);

            return Ok(resultado);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensaje = ex.Message });
        }
        catch (OverflowException)
        {
            return BadRequest(new
            {
                mensaje = "La cantidad solicitada supera el volumen que puede procesar el sistema."
            });
        }
    }
}

public sealed record PrepararDecantRequest(
    Guid PresentacionDecantId,
    int Unidades,
    Guid? BotellaAbiertaId = null);