using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class PedidoEntrega
{
    private PedidoEntrega()
    {
    }

    public PedidoEntrega(
        Guid pedidoId,
        string direccion,
        string ciudad,
        string? barrio = null,
        string? indicaciones = null)
    {
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("El pedido es obligatorio.");

        if (string.IsNullOrWhiteSpace(direccion))
            throw new ArgumentException("La dirección es obligatoria.");

        if (string.IsNullOrWhiteSpace(ciudad))
            throw new ArgumentException("La ciudad es obligatoria.");

        Id = Guid.NewGuid();
        PedidoId = pedidoId;

        Direccion = direccion.Trim();
        Ciudad = ciudad.Trim();
        Barrio = NormalizarOpcional(barrio);
        Indicaciones = NormalizarOpcional(indicaciones);

        Estado = EstadoEntrega.PendienteAsignacion;
        FechaCreacion = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PedidoId { get; private set; }

    public string Direccion { get; private set; } = string.Empty;

    public string Ciudad { get; private set; } = string.Empty;

    public string? Barrio { get; private set; }

    public string? Indicaciones { get; private set; }

    public Guid? DomiciliarioId { get; private set; }

    public EstadoEntrega Estado { get; private set; }

    public DateTimeOffset? FechaAsignacion { get; private set; }

    public DateTimeOffset? FechaRecogida { get; private set; }

    public DateTimeOffset? FechaEntrega { get; private set; }

    public string? UltimaNovedad { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset? FechaActualizacion { get; private set; }

    public Pedido Pedido { get; private set; } = null!;

    public void ActualizarDireccion(
        string direccion,
        string ciudad,
        string? barrio,
        string? indicaciones)
    {
        if (Estado is EstadoEntrega.Recogido
            or EstadoEntrega.EnCamino
            or EstadoEntrega.Entregado)
        {
            throw new InvalidOperationException(
                "No se puede modificar la dirección después de recoger el pedido.");
        }

        if (string.IsNullOrWhiteSpace(direccion))
            throw new ArgumentException("La dirección es obligatoria.");

        if (string.IsNullOrWhiteSpace(ciudad))
            throw new ArgumentException("La ciudad es obligatoria.");

        Direccion = direccion.Trim();
        Ciudad = ciudad.Trim();
        Barrio = NormalizarOpcional(barrio);
        Indicaciones = NormalizarOpcional(indicaciones);

        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void AsignarDomiciliario(Guid domiciliarioId)
    {
        if (domiciliarioId == Guid.Empty)
            throw new ArgumentException("El domiciliario es obligatorio.");

        if (Estado is EstadoEntrega.Recogido
            or EstadoEntrega.EnCamino
            or EstadoEntrega.Entregado
            or EstadoEntrega.Devuelto)
        {
            throw new InvalidOperationException(
                "No se puede asignar un domiciliario en el estado actual.");
        }

        DomiciliarioId = domiciliarioId;
        Estado = EstadoEntrega.DomiciliarioAsignado;
        FechaAsignacion = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void RegistrarRecogida(Guid domiciliarioId)
    {
        if (DomiciliarioId != domiciliarioId)
            throw new UnauthorizedAccessException(
                "El pedido no está asignado a este domiciliario.");

        if (Estado != EstadoEntrega.DomiciliarioAsignado)
            throw new InvalidOperationException(
                "El pedido debe tener un domiciliario asignado.");

        Estado = EstadoEntrega.Recogido;
        FechaRecogida = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void MarcarEnCamino(Guid domiciliarioId)
    {
        ValidarDomiciliario(domiciliarioId);

        if (Estado != EstadoEntrega.Recogido)
            throw new InvalidOperationException(
                "El pedido debe haber sido recogido.");

        Estado = EstadoEntrega.EnCamino;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void RegistrarEntrega(Guid domiciliarioId)
    {
        ValidarDomiciliario(domiciliarioId);

        if (Estado != EstadoEntrega.EnCamino)
            throw new InvalidOperationException(
                "El pedido debe estar en camino para registrar su entrega.");

        Estado = EstadoEntrega.Entregado;
        FechaEntrega = DateTimeOffset.UtcNow;
        FechaActualizacion = DateTimeOffset.UtcNow;
        UltimaNovedad = null;
    }

    public void RegistrarNovedad(
        Guid domiciliarioId,
        string descripcion)
    {
        ValidarDomiciliario(domiciliarioId);

        if (Estado is not (EstadoEntrega.Recogido or EstadoEntrega.EnCamino))
            throw new InvalidOperationException(
                "Solo se pueden registrar novedades durante una entrega en curso.");

        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción de la novedad es obligatoria.");

        if (descripcion.Trim().Length > 500)
            throw new ArgumentException(
                "La novedad no puede superar los 500 caracteres.");

        Estado = EstadoEntrega.Novedad;
        UltimaNovedad = descripcion.Trim();
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void ReanudarEntrega(Guid domiciliarioId)
    {
        ValidarDomiciliario(domiciliarioId);

        if (Estado != EstadoEntrega.Novedad)
            throw new InvalidOperationException(
                "El pedido no tiene una novedad pendiente.");

        Estado = EstadoEntrega.EnCamino;
        UltimaNovedad = null;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void RegistrarDevolucion(string motivo)
    {
        if (Estado is not (
            EstadoEntrega.Recogido
            or EstadoEntrega.EnCamino
            or EstadoEntrega.Novedad))
        {
            throw new InvalidOperationException(
                "No se puede devolver el pedido en su estado actual.");
        }

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("El motivo de devolución es obligatorio.");

        Estado = EstadoEntrega.Devuelto;
        UltimaNovedad = motivo.Trim();
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    private void ValidarDomiciliario(Guid domiciliarioId)
    {
        if (DomiciliarioId != domiciliarioId)
            throw new UnauthorizedAccessException(
                "Este pedido no está asignado al domiciliario indicado.");
    }

    private static string? NormalizarOpcional(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}