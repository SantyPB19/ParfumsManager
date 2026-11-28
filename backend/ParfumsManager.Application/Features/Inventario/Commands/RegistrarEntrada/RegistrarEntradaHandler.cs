using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;

namespace ParfumsManager.Application.Features.Inventario.Commands.RegistrarEntrada;

public sealed class RegistrarEntradaHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;
    private readonly IUnitOfWork _unitOfWork;

    public RegistrarEntradaHandler(
        IProductoRepository productos,
        IInventarioRepository inventario,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _inventario = inventario;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        RegistrarEntradaCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        ValidarIdentificadores(
            command.PerfumeriaId,
            command.PresentacionId,
            command.UsuarioSolicitanteId);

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

                inventario.RegistrarEntrada(
                    command.Cantidad,
                    command.Motivo,
                    command.UsuarioSolicitanteId);
            },
            cancellationToken);
    }

    private static void ValidarIdentificadores(
        Guid perfumeriaId,
        Guid presentacionId,
        Guid usuarioId)
    {
        if (perfumeriaId == Guid.Empty ||
            presentacionId == Guid.Empty ||
            usuarioId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería, presentación y usuario son obligatorios.");
        }
    }
}