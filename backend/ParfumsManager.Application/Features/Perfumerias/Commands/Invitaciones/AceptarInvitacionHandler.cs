
using System.Security.Cryptography;
using System.Text;
using ParfumsManager.Application.Abstractions.Authentication;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed class AceptarInvitacionHandler
{
    private readonly IInvitacionPerfumeriaRepository _invitaciones;
    private readonly IIdentityService _identityService;
    private readonly IUnitOfWork _unitOfWork;

    public AceptarInvitacionHandler(
        IInvitacionPerfumeriaRepository invitaciones,
        IIdentityService identityService,
        IUnitOfWork unitOfWork)
    {
        _invitaciones = invitaciones;
        _identityService = identityService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(
        AceptarInvitacionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.Token))
            throw new ArgumentException("El token de invitación es obligatorio.");

        if (command.Token.Length > 256)
            throw new ArgumentException("El token de invitación no es válido.");

        if (command.UsuarioId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio.");

        var usuario = await _identityService.ObtenerUsuarioActivoAsync(
            command.UsuarioId,
            cancellationToken);

        if (usuario is null)
            throw new UnauthorizedAccessException(
                "La cuenta no existe o se encuentra inactiva.");

        var tokenHash = CalcularHash(command.Token);

        var invitacion = await _invitaciones.ObtenerPorTokenHashAsync(
            tokenHash,
            cancellationToken);

        if (invitacion is null)
            throw new KeyNotFoundException(
                "La invitación no existe o el enlace no es válido.");

        var correoNormalizado = usuario.Correo.Trim().ToUpperInvariant();

        if (invitacion.CorreoNormalizado != correoNormalizado)
            throw new UnauthorizedAccessException(
                "Esta invitación pertenece a otro correo electrónico.");

        if (invitacion.Estado != EstadoInvitacion.Pendiente)
            throw new InvalidOperationException(
                "La invitación ya no está pendiente.");

        if (DateTimeOffset.UtcNow >= invitacion.FechaExpiracion)
        {
            await _unitOfWork.EjecutarEnTransaccionAsync(
                _ =>
                {
                    invitacion.Expirar();
                    return Task.CompletedTask;
                },
                cancellationToken);

            throw new InvalidOperationException(
                "La invitación ha expirado.");
        }

        var membresiaExiste = await _invitaciones.ExisteMembresiaAsync(
            invitacion.PerfumeriaId,
            usuario.Id,
            cancellationToken);

        if (membresiaExiste)
            throw new InvalidOperationException(
                "Ya existe una membresía para este usuario en esta perfumería. Contacta al administrador.");

        await _unitOfWork.EjecutarEnTransaccionAsync(
            _ =>
            {
                invitacion.Aceptar(usuario.Id, usuario.Correo);

                var membresia = new PerfumeriaUsuario(
                    invitacion.PerfumeriaId,
                    usuario.Id,
                    invitacion.Rol);

                membresia.Activar();

                _invitaciones.AgregarMembresia(membresia);

                return Task.CompletedTask;
            },
            cancellationToken);

        return invitacion.PerfumeriaId;
    }

    private static string CalcularHash(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
