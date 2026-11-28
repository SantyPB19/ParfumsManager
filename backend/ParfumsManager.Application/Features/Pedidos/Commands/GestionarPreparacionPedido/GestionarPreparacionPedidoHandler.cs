
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Pedidos.Commands.GestionarPreparacionPedido;

public sealed class GestionarPreparacionPedidoHandler
{
    private readonly IPerfumeriaRepository _perfumeriaRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GestionarPreparacionPedidoHandler(
        IPerfumeriaRepository perfumeriaRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _perfumeriaRepository = perfumeriaRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<Pedido> IniciarPreparacionAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        return EjecutarTransicionAsync(
            perfumeriaId,
            pedidoId,
            usuarioId,
            pedido => pedido.IniciarPreparacion(),
            cancellationToken);
    }

    public Task<Pedido> MarcarListoParaRecogerAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        return EjecutarTransicionAsync(
            perfumeriaId,
            pedidoId,
            usuarioId,
            pedido => pedido.MarcarListoParaRecoger(),
            cancellationToken);
    }

    private async Task<Pedido> EjecutarTransicionAsync(
        Guid perfumeriaId,
        Guid pedidoId,
        Guid usuarioId,
        Action<Pedido> transicion,
        CancellationToken cancellationToken)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (pedidoId == Guid.Empty)
            throw new ArgumentException("El identificador del pedido no es válido.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El usuario autenticado no es válido.");

        var membresia = await _perfumeriaRepository.ObtenerMembresiaAsync(
            perfumeriaId,
            usuarioId,
            cancellationToken);

        if (membresia is null ||
            membresia.Estado != EstadoMembresia.Activa ||
            !membresia.Perfumeria.Activa)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene acceso a esta perfumería.");
        }

        if (membresia.Rol is not RolPerfumeria.Propietario
            and not RolPerfumeria.Administrador
            and not RolPerfumeria.Vendedor)
        {
            throw new UnauthorizedAccessException(
                "El usuario no tiene permisos para gestionar la preparación de pedidos.");
        }

        var pedido = await _pedidoRepository.ObtenerPorIdAsync(
            perfumeriaId,
            pedidoId,
            cancellationToken);

        if (pedido is null)
            throw new KeyNotFoundException("No se encontró el pedido.");

        await _unitOfWork.EjecutarEnTransaccionAsync(
            _ =>
            {
                transicion(pedido);
                return Task.CompletedTask;
            },
            cancellationToken);

        return pedido;
    }
}
