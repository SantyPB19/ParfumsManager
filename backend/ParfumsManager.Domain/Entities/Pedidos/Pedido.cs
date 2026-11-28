using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class Pedido
{
    private Pedido()
    {
    }

    public Pedido(
        Guid perfumeriaId,
        string numeroPedido,
        Guid usuarioCreadorId,
        string clienteNombre,
        string clienteTelefono,
        string? clienteCorreo,
        MetodoPago metodoPago,
        decimal costoDomicilio,
        Guid? clienteUsuarioId = null)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (usuarioCreadorId == Guid.Empty)
            throw new ArgumentException("El usuario creador es obligatorio.");

        if (string.IsNullOrWhiteSpace(numeroPedido))
            throw new ArgumentException("El número de pedido es obligatorio.");

        if (string.IsNullOrWhiteSpace(clienteNombre))
            throw new ArgumentException("El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(clienteTelefono))
            throw new ArgumentException("El teléfono del cliente es obligatorio.");

        if (costoDomicilio < 0)
            throw new ArgumentOutOfRangeException(nameof(costoDomicilio));

        if (!Enum.IsDefined(metodoPago))
            throw new ArgumentOutOfRangeException(nameof(metodoPago));

        if (clienteUsuarioId == Guid.Empty)
            throw new ArgumentException("El usuario cliente no es válido.");

        Id = Guid.NewGuid();
        PerfumeriaId = perfumeriaId;
        NumeroPedido = numeroPedido.Trim();

        UsuarioCreadorId = usuarioCreadorId;
        ClienteUsuarioId = clienteUsuarioId;

        ClienteNombre = clienteNombre.Trim();
        ClienteTelefono = clienteTelefono.Trim();
        ClienteCorreo = NormalizarCorreo(clienteCorreo);

        MetodoPago = metodoPago;
        EstadoPago = EstadoPago.Pendiente;
        Estado = EstadoPedido.PendienteConfirmacion;

        CostoDomicilio = costoDomicilio;

        Subtotal = 0;
        DescuentoTotal = 0;
        Total = costoDomicilio;

        FechaCreacion = DateTimeOffset.UtcNow;

        Detalles = new List<PedidoDetalle>();
    }

    public Guid Id { get; private set; }

    public Guid PerfumeriaId { get; private set; }

    public string NumeroPedido { get; private set; } = string.Empty;

    public Guid UsuarioCreadorId { get; private set; }

    public Guid? ClienteUsuarioId { get; private set; }

    public string ClienteNombre { get; private set; } = string.Empty;

    public string ClienteTelefono { get; private set; } = string.Empty;

    public string? ClienteCorreo { get; private set; }

    public decimal Subtotal { get; private set; }

    public decimal DescuentoTotal { get; private set; }

    public decimal CostoDomicilio { get; private set; }

    public decimal Total { get; private set; }

    public EstadoPedido Estado { get; private set; }

    public MetodoPago MetodoPago { get; private set; }

    public EstadoPago EstadoPago { get; private set; }

    public Guid? VentaId { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset? FechaActualizacion { get; private set; }

    public DateTimeOffset? FechaConfirmacion { get; private set; }

    public DateTimeOffset? FechaRecogida { get; private set; }

    public DateTimeOffset? FechaEntrega { get; private set; }

    public DateTimeOffset? FechaCancelacion { get; private set; }

    public string? MotivoCancelacion { get; private set; }

    public Perfumeria Perfumeria { get; private set; } = null!;

    public ICollection<PedidoDetalle> Detalles { get; private set; }
        = new List<PedidoDetalle>();

    public PedidoEntrega Entrega { get; private set; } = null!;

    public void AgregarDetalle(PedidoDetalle detalle)
    {
        ArgumentNullException.ThrowIfNull(detalle);

        if (Estado != EstadoPedido.PendienteConfirmacion)
            throw new InvalidOperationException(
                "Solo se pueden agregar productos a un pedido pendiente de confirmación.");

        if (detalle.PedidoId != Id)
            throw new ArgumentException(
                "El detalle no pertenece a este pedido.");

        if (Detalles.Any(x =>
            x.ProductoId == detalle.ProductoId &&
            x.PresentacionId == detalle.PresentacionId))
        {
            throw new InvalidOperationException(
                "El producto y presentación ya existen en este pedido.");
        }

        Detalles.Add(detalle);
        RecalcularTotales();
    }

    public void EstablecerEntrega(PedidoEntrega entrega)
    {
        ArgumentNullException.ThrowIfNull(entrega);

        if (Estado != EstadoPedido.PendienteConfirmacion)
            throw new InvalidOperationException(
                "La entrega solo se puede configurar antes de confirmar el pedido.");

        if (entrega.PedidoId != Id)
            throw new ArgumentException(
                "La entrega no pertenece a este pedido.");

        Entrega = entrega;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void Confirmar()
    {
        if (Estado != EstadoPedido.PendienteConfirmacion)
            throw new InvalidOperationException(
                "El pedido no está pendiente de confirmación.");

        if (Detalles.Count == 0)
            throw new InvalidOperationException(
                "El pedido debe tener al menos un producto.");

        if (Entrega is null)
            throw new InvalidOperationException(
                "El pedido debe tener información de entrega.");

        Estado = EstadoPedido.Confirmado;
        FechaConfirmacion = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void IniciarPreparacion()
    {
        if (Estado != EstadoPedido.Confirmado)
            throw new InvalidOperationException(
                "Solo se pueden preparar pedidos confirmados.");

        Estado = EstadoPedido.EnPreparacion;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void MarcarListoParaRecoger()
    {
        if (Estado != EstadoPedido.EnPreparacion)
            throw new InvalidOperationException(
                "El pedido debe estar en preparación.");

        Estado = EstadoPedido.ListoParaRecoger;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void RegistrarRecogida(Guid ventaId)
    {
        if (Estado != EstadoPedido.ListoParaRecoger)
            throw new InvalidOperationException(
                "El pedido debe estar listo para recoger.");

        if (ventaId == Guid.Empty)
            throw new ArgumentException("La venta es obligatoria.");

        if (VentaId.HasValue)
            throw new InvalidOperationException(
                "Este pedido ya tiene una venta asociada.");

        VentaId = ventaId;
        Estado = EstadoPedido.Recogido;
        FechaRecogida = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void MarcarEnCamino()
    {
        if (Estado != EstadoPedido.Recogido)
            throw new InvalidOperationException(
                "El pedido debe haber sido recogido.");

        Estado = EstadoPedido.EnCamino;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void RegistrarEntrega()
    {
        if (Estado != EstadoPedido.EnCamino)
            throw new InvalidOperationException(
                "El pedido debe estar en camino.");

        Estado = EstadoPedido.Entregado;
        FechaEntrega = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void ActualizarEstadoPago(EstadoPago nuevoEstado)
    {
        if (!Enum.IsDefined(nuevoEstado))
            throw new ArgumentOutOfRangeException(nameof(nuevoEstado));

        if (EstadoPago == EstadoPago.Reembolsado)
            throw new InvalidOperationException(
                "Un pago reembolsado no puede modificarse.");

        if (nuevoEstado == EstadoPago.Pendiente &&
            EstadoPago != EstadoPago.Pendiente)
        {
            throw new InvalidOperationException(
                "No se puede regresar un pago a pendiente.");
        }

        EstadoPago = nuevoEstado;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void Cancelar(string motivo)
    {
        if (Estado is EstadoPedido.Entregado or EstadoPedido.Cancelado)
            throw new InvalidOperationException(
                "El pedido no se puede cancelar en su estado actual.");

        if (Estado is EstadoPedido.Recogido or EstadoPedido.EnCamino)
            throw new InvalidOperationException(
                "El pedido ya salió de la perfumería. Debe gestionarse como devolución.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("El motivo de cancelación es obligatorio.");

        Estado = EstadoPedido.Cancelado;
        MotivoCancelacion = motivo.Trim();
        FechaCancelacion = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    private void RecalcularTotales()
    {
        Subtotal = Detalles.Sum(x => x.Subtotal);
        DescuentoTotal = Detalles.Sum(
            x => x.DescuentoUnitario * x.Cantidad);

        Total = Subtotal - DescuentoTotal + CostoDomicilio;
    }

    private static string? NormalizarCorreo(string? correo) =>
        string.IsNullOrWhiteSpace(correo)
            ? null
            : correo.Trim().ToLowerInvariant();
}