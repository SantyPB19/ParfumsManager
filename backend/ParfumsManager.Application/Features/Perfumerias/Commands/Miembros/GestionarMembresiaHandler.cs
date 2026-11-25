using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Miembros;

public sealed class GestionarMembresiaHandler
{
    private readonly IPerfumeriaRepository _perfumerias;
    private readonly IUnitOfWork _unitOfWork;

    public GestionarMembresiaHandler(
        IPerfumeriaRepository perfumerias,
        IUnitOfWork unitOfWork)
    {
        _perfumerias = perfumerias;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        GestionarMembresiaCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.");

        if (command.UsuarioObjetivoId == Guid.Empty)
            throw new ArgumentException(
                "El usuario que se desea gestionar es obligatorio.");

        if (command.UsuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException(
                "El usuario solicitante es obligatorio.");

        if (!Enum.IsDefined(command.Accion))
            throw new ArgumentException(
                "La acción de administración no es válida.");

        if (command.UsuarioObjetivoId == command.UsuarioSolicitanteId)
            throw new InvalidOperationException(
                "No puedes gestionar tu propia membresía mediante esta operación.");

        if (command.Accion == AccionGestionMembresia.CambiarRol)
        {
            if (command.NuevoRol is null)
                throw new ArgumentException(
                    "Debes indicar el nuevo rol del miembro.");

            if (!Enum.IsDefined(command.NuevoRol.Value))
                throw new ArgumentException(
                    "El rol indicado no es válido.");

            if (command.NuevoRol == RolPerfumeria.Propietario)
                throw new InvalidOperationException(
                    "No se puede asignar el rol de propietario mediante un cambio de rol.");
        }
        else if (command.NuevoRol is not null)
        {
            throw new ArgumentException(
                "No debes indicar un nuevo rol para esta acción.");
        }

        var autorizado =
            await _perfumerias.UsuarioPuedeGestionarMembresiaAsync(
                command.PerfumeriaId,
                command.UsuarioSolicitanteId,
                command.UsuarioObjetivoId,
                command.NuevoRol,
                cancellationToken);

        if (!autorizado)
            throw new UnauthorizedAccessException(
                "No tienes permisos para gestionar esta membresía.");

        var membresia = await _perfumerias.ObtenerMembresiaAsync(
            command.PerfumeriaId,
            command.UsuarioObjetivoId,
            cancellationToken);

        if (membresia is null)
            throw new KeyNotFoundException(
                "No se encontró al miembro en esta perfumería.");

        await _unitOfWork.EjecutarEnTransaccionAsync(
            ct =>
            {
                switch (command.Accion)
                {
                    case AccionGestionMembresia.CambiarRol:
                        membresia.CambiarRol(command.NuevoRol!.Value);
                        break;

                    case AccionGestionMembresia.Suspender:
                        membresia.Suspender();
                        break;

                    case AccionGestionMembresia.Reactivar:
                        membresia.Reactivar();
                        break;

                    case AccionGestionMembresia.Retirar:
                        membresia.Retirar();
                        break;

                    default:
                        throw new ArgumentOutOfRangeException(
                            nameof(command.Accion),
                            "La acción de administración no es válida.");
                }

                return Task.CompletedTask;
            },
            cancellationToken);
    }
}