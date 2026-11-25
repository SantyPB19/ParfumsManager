
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed class CancelarInvitacionHandler
{
    private readonly IInvitacionPerfumeriaRepository _invitaciones;
    private readonly IUnitOfWork _unitOfWork;

    public CancelarInvitacionHandler(
        IInvitacionPerfumeriaRepository invitaciones,
        IUnitOfWork unitOfWork)
    {
        _invitaciones = invitaciones;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> HandleAsync(
        CancelarInvitacionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (command.InvitacionId == Guid.Empty)
            throw new ArgumentException("La invitación es obligatoria.");

        if (command.UsuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException("El usuario solicitante es obligatorio.");

        var autorizado =
            await _invitaciones.UsuarioPuedeCancelarInvitacionAsync(
                command.PerfumeriaId,
                command.UsuarioSolicitanteId,
                cancellationToken);

        if (!autorizado)
            throw new UnauthorizedAccessException(
                "No tienes permisos para cancelar invitaciones en esta perfumería.");

        var invitacion = await _invitaciones.ObtenerPorIdAsync(
            command.PerfumeriaId,
            command.InvitacionId,
            cancellationToken);

        if (invitacion is null)
            throw new KeyNotFoundException(
                "No se encontró la invitación en esta perfumería.");

        if (invitacion.Estado != EstadoInvitacion.Pendiente)
            throw new InvalidOperationException(
                "Solo se pueden cancelar invitaciones pendientes.");

        var estaExpirada =
            DateTimeOffset.UtcNow >= invitacion.FechaExpiracion;

        await _unitOfWork.EjecutarEnTransaccionAsync(
            ct =>
            {
                if (estaExpirada)
                    invitacion.Expirar();
                else
                    invitacion.Cancelar();

                return Task.CompletedTask;
            },
            cancellationToken);

        // true: cancelada. false: ya había vencido y se marcó como expirada.
        return !estaExpirada;
    }
}
