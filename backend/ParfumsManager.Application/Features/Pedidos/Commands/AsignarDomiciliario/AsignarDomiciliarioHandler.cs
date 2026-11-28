
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Commands.AsignarDomiciliario;

public sealed class AsignarDomiciliarioHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AsignarDomiciliarioHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Pedido> EjecutarAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        Guid usuarioSolicitanteId,
        Guid domiciliarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (pedidoId == Guid.Empty)
            throw new ArgumentException("El pedido no es válido.");

        if (usuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException("El usuario autenticado no es válido.");

        if (domiciliarioId == Guid.Empty)
            throw new ArgumentException("El domiciliario es obligatorio.");

        // Validar quién realiza la asignación.
        var membresiaSolicitante =
            await _perfumeriaRepository.ObtenerMembresiaAsync(
                perfumeriaId,
                usuarioSolicitanteId,
                cancellationToken);

        if (membresiaSolicitante is null ||
            membresiaSolicitante.Estado != EstadoMembresia.Activa ||
            !membresiaSolicitante.Perfumeria.Activa)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene acceso a esta perfumería.");
        }

        if (membresiaSolicitante.Rol is not RolPerfumeria.Propietario
            and not RolPerfumeria.Administrador)
        {
            throw new UnauthorizedAccessException(
                "Solo el propietario o administrador puede asignar domiciliarios.");
        }

        // Validar que el domiciliario pertenezca a esta perfumería.
        var membresiaDomiciliario =
            await _perfumeriaRepository.ObtenerMembresiaAsync(
                perfumeriaId,
                domiciliarioId,
                cancellationToken);

        if (membresiaDomiciliario is null ||
            membresiaDomiciliario.Estado != EstadoMembresia.Activa ||
            !membresiaDomiciliario.Perfumeria.Activa)
        {
            throw new InvalidOperationException(
                "El domiciliario no tiene una membresía activa en esta perfumería.");
        }

        if (membresiaDomiciliario.Rol != RolPerfumeria.Domiciliario)
        {
            throw new InvalidOperationException(
                "El usuario seleccionado no tiene el rol de domiciliario.");
        }

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(
            perfumeriaId,
            pedidoId,
            cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("No se encontró el pedido.");

        if (pedido.Estado != EstadoPedido.ListoParaRecoger)
        {
            throw new InvalidOperationException(
                "Solo se pueden asignar domiciliarios a pedidos listos para recoger.");
        }

        if (pedido.Entrega is null)
        {
            throw new InvalidOperationException(
                "El pedido no tiene información de entrega.");
        }

        await _unitOfWork.EjecutarEnTransaccionAsync(
            _ =>
            {
                pedido.Entrega.AsignarDomiciliario(domiciliarioId);
                return Task.CompletedTask;
            },
            cancellationToken);

        return pedido;
    }
}
