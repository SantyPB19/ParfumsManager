using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;

namespace ParfumsManager.Application.Features.Inventario.Commands.AjustarExistencias;

public sealed class AjustarExistenciasHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;
    private readonly IUnitOfWork _unitOfWork;

    public AjustarExistenciasHandler(
        IProductoRepository productos,
        IInventarioRepository inventario,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _inventario = inventario;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        AjustarExistenciasCommand command,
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

                inventario.AjustarExistencias(
                    command.UnidadesNuevas,
                    command.Motivo,
                    command.UsuarioSolicitanteId);
            },
            cancellationToken);
    }
}