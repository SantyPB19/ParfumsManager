
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed class CrearInvitacionHandler
{
    private readonly IInvitacionPerfumeriaRepository _invitaciones;
    private readonly IUnitOfWork _unitOfWork;

    public CrearInvitacionHandler(
        IInvitacionPerfumeriaRepository invitaciones,
        IUnitOfWork unitOfWork)
    {
        _invitaciones = invitaciones;
        _unitOfWork = unitOfWork;
    }

    public async Task<InvitacionCreadaResult> HandleAsync(
        CrearInvitacionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.");

        if (command.UsuarioInvitadorId == Guid.Empty)
            throw new ArgumentException(
                "El usuario que invita es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Correo))
            throw new ArgumentException(
                "El correo es obligatorio.");

        if (command.Correo.Trim().Length > 254)
            throw new ArgumentException(
                "El correo no puede superar los 254 caracteres.");

        if (!MailAddress.TryCreate(command.Correo.Trim(), out var direccion))
            throw new ArgumentException(
                "El correo electrónico no tiene un formato válido.");

        if (direccion.Address != command.Correo.Trim())
            throw new ArgumentException(
                "El correo electrónico no tiene un formato válido.");

        var correo = direccion.Address.Trim();
        var correoNormalizado = correo.ToUpperInvariant();

        var rolSolicitado = command.Rol;

        if (!Enum.IsDefined(rolSolicitado) ||
            rolSolicitado == Domain.Enums.RolPerfumeria.Propietario)
        {
            throw new ArgumentException(
                "No se puede asignar el rol de propietario mediante una invitación.");
        }

        var puedeInvitar = await _invitaciones.UsuarioPuedeInvitarAsync(
            command.PerfumeriaId,
            command.UsuarioInvitadorId,
            rolSolicitado,
            cancellationToken);

        if (!puedeInvitar)
            throw new UnauthorizedAccessException(
                "No tienes permisos para invitar usuarios con ese rol.");

        var membresiaExiste = await _invitaciones.ExisteMembresiaPorCorreoAsync(
            command.PerfumeriaId,
            correoNormalizado,
            cancellationToken);

        if (membresiaExiste)
            throw new InvalidOperationException(
                "Este correo ya pertenece a la perfumería.");

        var invitacionPendienteExiste =
            await _invitaciones.ExisteInvitacionPendienteAsync(
                command.PerfumeriaId,
                correoNormalizado,
                cancellationToken);

        if (invitacionPendienteExiste)
            throw new InvalidOperationException(
                "Ya existe una invitación pendiente para este correo.");

        var token = GenerarTokenSeguro();
        var tokenHash = CalcularHash(token);

        var fechaCreacion = DateTimeOffset.UtcNow;
        var fechaExpiracion = fechaCreacion.AddDays(7);

        var invitacion = new InvitacionPerfumeria(
            command.PerfumeriaId,
            correo,
            rolSolicitado,
            tokenHash,
            command.UsuarioInvitadorId,
            fechaExpiracion);

        await _unitOfWork.EjecutarEnTransaccionAsync(
            ct =>
            {
                _invitaciones.Agregar(invitacion);
                return Task.CompletedTask;
            },
            cancellationToken);

        return new InvitacionCreadaResult(
            invitacion.Id,
            invitacion.PerfumeriaId,
            invitacion.Correo,
            invitacion.Rol.ToString(),
            token,
            invitacion.FechaCreacion,
            invitacion.FechaExpiracion);
    }

    private static string GenerarTokenSeguro()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);

        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    private static string CalcularHash(string token)
    {
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = SHA256.HashData(bytes);

        return Convert.ToHexString(hash);
    }
}
