using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;

namespace ParfumsManager.Application.Features.Inventario.Commands.RegistrarSalida;

public sealed class RegistrarSalidaHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarSalidaHandler(
        IProductoRepository productos,
        IInventarioRepository inventario,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _inventario = inventario;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        RegistrarSalidaCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PerfumeriaId == Guid.Empty ||
            command.PresentacionId == Guid.Empty ||
            command.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería, presentación y usuario son obligatorios.");
        }

        var puedeGestionar =
            await _productos.UsuarioPuedeGestionarCatalogoAsync(
                command.PerfumeriaId,
                command.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedeGestionar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para modificar el inventario de esta perfumería.");
        }

        await _unitOfWork.EjecutarEnTransaccionAsync(
            async ct =>
            {
                var inventario = await _inventario.ObtenerPorPresentacionAsync(
                    command.PerfumeriaId,
                    command.PresentacionId,
                    ct);

                if (inventario is null)
                {
                    throw new KeyNotFoundException(
                        "No se encontró inventario para la presentación indicada.");
                }

                inventario.RegistrarSalida(
                    command.Cantidad,
                    command.Motivo,
                    command.UsuarioSolicitanteId);
            },
            cancellationToken);
    }
}