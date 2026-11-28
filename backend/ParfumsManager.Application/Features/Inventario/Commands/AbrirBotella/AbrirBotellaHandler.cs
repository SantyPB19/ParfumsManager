
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Features.Inventario.Commands.AbrirBotella;

public sealed class AbrirBotellaHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;
    private readonly IBotellaAbiertaRepository _botellasAbiertas;
    private readonly IUnitOfWork _unitOfWork;

    public AbrirBotellaHandler(
        IProductoRepository productos,
        IInventarioRepository inventario,
        IBotellaAbiertaRepository botellasAbiertas,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _inventario = inventario;
        _botellasAbiertas = botellasAbiertas;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        AbrirBotellaCommand command,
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
                "No tienes permisos para abrir botellas en esta perfumería.");
        }

        await _unitOfWork.EjecutarEnTransaccionAsync(
            async ct =>
            {
                var inventario =
                    await _inventario.ObtenerPorPresentacionAsync(
                        command.PerfumeriaId,
                        command.PresentacionId,
                        ct);

                if (inventario is null)
                {
                    throw new KeyNotFoundException(
                        "No se encontró inventario de frascos completos para la presentación indicada.");
                }

                var presentacion = inventario.Presentacion;
                var producto = presentacion.Producto;

                if (!presentacion.Activa)
                {
                    throw new InvalidOperationException(
                        "La presentación está inactiva y no se puede abrir.");
                }

                if (!producto.Activo)
                {
                    throw new InvalidOperationException(
                        "El producto está inactivo y no se puede abrir.");
                }

                if (presentacion.Tipo != TipoPresentacion.FrascoCompleto)
                {
                    throw new InvalidOperationException(
                        "Solamente se pueden abrir presentaciones de frasco completo.");
                }

                if (presentacion.VolumenMl <= 0)
                {
                    throw new InvalidOperationException(
                        "El volumen de la presentación no es válido.");
                }

                inventario.RegistrarSalida(
                    1,
                    "Apertura de botella madre para preparación de decants",
                    command.UsuarioSolicitanteId);

                var botella = BotellaAbierta.Crear(
                    command.PerfumeriaId,
                    producto.Id,
                    presentacion.Id,
                    presentacion.VolumenMl,
                    command.UsuarioSolicitanteId);

                _botellasAbiertas.Agregar(botella);
            },
            cancellationToken);
    }
}
