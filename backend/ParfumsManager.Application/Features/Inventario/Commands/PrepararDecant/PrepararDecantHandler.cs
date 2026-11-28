using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Application.Features.Inventario.Commands.PrepararDecant;

public sealed class PrepararDecantHandler
{
    private readonly IProductoRepository _productos;
    private readonly IInventarioRepository _inventario;
    private readonly IBotellaAbiertaRepository _botellas;
    private readonly IUnitOfWork _unitOfWork;

    public PrepararDecantHandler(
        IProductoRepository productos,
        IInventarioRepository inventario,
        IBotellaAbiertaRepository botellas,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _inventario = inventario;
        _botellas = botellas;
        _unitOfWork = unitOfWork;
    }

    public async Task<PreparacionDecantResultadoDto> HandleAsync(
        PrepararDecantCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.PerfumeriaId == Guid.Empty ||
            command.PresentacionDecantId == Guid.Empty ||
            command.UsuarioSolicitanteId == Guid.Empty)
        {
            throw new ArgumentException(
                "Los identificadores de perfumería, presentación y usuario son obligatorios.");
        }

        if (command.Unidades <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(command.Unidades),
                "La cantidad de decants debe ser mayor que cero.");
        }

        var puedePreparar =
            await _productos.UsuarioPuedePrepararDecantsAsync(
                command.PerfumeriaId,
                command.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedePreparar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para preparar decants en esta perfumería.");
        }

        var puedeElegirBotellaManualmente = false;

        if (command.BotellaAbiertaId.HasValue)
        {
            puedeElegirBotellaManualmente =
                await _productos.UsuarioPuedeGestionarCatalogoAsync(
                    command.PerfumeriaId,
                    command.UsuarioSolicitanteId,
                    cancellationToken);

            if (!puedeElegirBotellaManualmente)
            {
                throw new UnauthorizedAccessException(
                    "Solo el propietario o administrador puede seleccionar manualmente la botella madre.");
            }
        }

        PreparacionDecantResultadoDto? resultado = null;

        await _unitOfWork.EjecutarEnTransaccionAsync(
            async ct =>
            {
                // 1. Bloquear el inventario de decants antes de consultarlo.
                await _inventario.BloquearInventariosDecantAsync(
                    new[] { command.PresentacionDecantId },
                    ct);

                // 2. Consultar el inventario ya protegido por el bloqueo.
                var inventarioDecant =
                    await _inventario.ObtenerDecantPorPresentacionAsync(
                        command.PerfumeriaId,
                        command.PresentacionDecantId,
                        ct);

                if (inventarioDecant is null)
                {
                    throw new KeyNotFoundException(
                        "No se encontró un inventario activo para la presentación de decant indicada.");
                }

                var presentacion = inventarioDecant.Presentacion;
                var producto = presentacion.Producto;

                if (!producto.Activo || !presentacion.Activa)
                {
                    throw new InvalidOperationException(
                        "El producto o la presentación de decant están inactivos.");
                }

                var volumenPorUnidadMl = presentacion.VolumenMl;

                if (volumenPorUnidadMl <= 0)
                {
                    throw new InvalidOperationException(
                        "El volumen de la presentación de decant no es válido.");
                }

                var volumenTotalMl = checked(
                    command.Unidades * volumenPorUnidadMl);

                // 3. Bloquear las botellas disponibles de este producto.
                await _botellas.BloquearDisponiblesPorProductoAsync(
                    command.PerfumeriaId,
                    producto.Id,
                    ct);

                // 4. Consultar nuevamente las botellas después del bloqueo.
                var botellasDisponibles =
                    await _botellas.ObtenerDisponiblesPorProductoAsync(
                        command.PerfumeriaId,
                        producto.Id,
                        ct);

                BotellaAbierta? botellaSeleccionada;

                if (command.BotellaAbiertaId.HasValue)
                {
                    botellaSeleccionada = botellasDisponibles
                        .FirstOrDefault(b =>
                            b.Id == command.BotellaAbiertaId.Value);

                    if (botellaSeleccionada is null)
                    {
                        throw new KeyNotFoundException(
                            "La botella seleccionada no existe, no pertenece a este producto o no está disponible.");
                    }

                    if (botellaSeleccionada.VolumenDisponibleMl < volumenTotalMl)
                    {
                        throw new InvalidOperationException(
                            "La botella seleccionada no tiene suficiente volumen para preparar los decants solicitados.");
                    }
                }
                else
                {
                    botellaSeleccionada = botellasDisponibles
                        .Where(b =>
                            b.VolumenDisponibleMl >= volumenTotalMl)
                        .OrderBy(b => b.VolumenDisponibleMl)
                        .ThenBy(b => b.FechaApertura)
                        .FirstOrDefault();

                    if (botellaSeleccionada is null)
                    {
                        throw new InvalidOperationException(
                            "No hay ninguna botella abierta con suficiente volumen para preparar los decants solicitados.");
                    }
                }

                // 5. Consumir el volumen de la botella seleccionada.
                botellaSeleccionada.Consumir(
                    volumenTotalMl,
                    command.UsuarioSolicitanteId);

                // 6. Registrar la preparación.
                var preparacion = PreparacionDecant.Crear(
                    botellaSeleccionada.Id,
                    inventarioDecant.Id,
                    command.Unidades,
                    volumenPorUnidadMl,
                    command.UsuarioSolicitanteId);

                botellaSeleccionada.Preparaciones.Add(preparacion);
                inventarioDecant.Preparaciones.Add(preparacion);

                // 7. Actualizar el inventario de decants y registrar su movimiento.
                inventarioDecant.RegistrarPreparacion(
                    command.Unidades,
                    "Preparación de decants",
                    command.UsuarioSolicitanteId,
                    preparacion.Id);

                resultado = new PreparacionDecantResultadoDto(
                    preparacion.Id,
                    botellaSeleccionada.Id,
                    presentacion.Id,
                    producto.Id,
                    producto.Marca,
                    producto.Nombre,
                    preparacion.UnidadesPreparadas,
                    preparacion.VolumenPorUnidadMl,
                    preparacion.VolumenTotalConsumidoMl,
                    botellaSeleccionada.VolumenDisponibleMl,
                    inventarioDecant.UnidadesDisponibles,
                    preparacion.Fecha);
            },
            cancellationToken);

        return resultado!;
    }
}