using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

/// <summary>
/// Existencias de frascos completos y cerrados de una presentación.
/// Los mililitros de botellas abiertas y los decants se controlan por separado.
/// </summary>
public class InventarioProducto
{
    private InventarioProducto()
    {
        // Constructor requerido por Entity Framework Core.
    }

    internal InventarioProducto(Guid presentacionId)
    {
        if (presentacionId == Guid.Empty)
            throw new ArgumentException(
                "La presentación es obligatoria.",
                nameof(presentacionId));

        Id = Guid.NewGuid();
        PresentacionId = presentacionId;
        UnidadesDisponibles = 0;
        FechaCreacion = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PresentacionId { get; private set; }

    public int UnidadesDisponibles { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset? FechaActualizacion { get; private set; }

    public ProductoPresentacion Presentacion { get; private set; } = null!;

    public ICollection<MovimientoInventario> Movimientos { get; private set; }
        = new List<MovimientoInventario>();

    public MovimientoInventario RegistrarEntrada(
        int cantidad,
        string motivo,
        Guid usuarioId)
    {
        ValidarMovimiento(cantidad, motivo, usuarioId);

        var anterior = UnidadesDisponibles;
        UnidadesDisponibles = checked(UnidadesDisponibles + cantidad);
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventario.Entrada,
            cantidad,
            anterior,
            motivo,
            usuarioId);
    }

    public MovimientoInventario RegistrarSalida(
        int cantidad,
        string motivo,
        Guid usuarioId)
    {
        ValidarMovimiento(cantidad, motivo, usuarioId);

        if (cantidad > UnidadesDisponibles)
            throw new InvalidOperationException(
                "No hay suficientes frascos completos disponibles para realizar esta salida.");

        var anterior = UnidadesDisponibles;
        UnidadesDisponibles -= cantidad;
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventario.Salida,
            cantidad,
            anterior,
            motivo,
            usuarioId);
    }

    public MovimientoInventario AjustarExistencias(
        int unidadesNuevas,
        string motivo,
        Guid usuarioId)
    {
        if (unidadesNuevas < 0)
            throw new ArgumentOutOfRangeException(
                nameof(unidadesNuevas),
                "Las existencias no pueden ser negativas.");

        ValidarMotivoYUsuario(motivo, usuarioId);

        var anterior = UnidadesDisponibles;

        if (anterior == unidadesNuevas)
            throw new InvalidOperationException(
                "La cantidad nueva debe ser diferente de las existencias actuales.");

        UnidadesDisponibles = unidadesNuevas;
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventario.Ajuste,
            Math.Abs(unidadesNuevas - anterior),
            anterior,
            motivo,
            usuarioId);
    }

    private MovimientoInventario AgregarMovimiento(
        TipoMovimientoInventario tipo,
        int cantidad,
        int unidadesAnteriores,
        string motivo,
        Guid usuarioId)
    {
        var movimiento = new MovimientoInventario(
            Id,
            tipo,
            cantidad,
            unidadesAnteriores,
            UnidadesDisponibles,
            motivo,
            usuarioId);

        Movimientos.Add(movimiento);

        return movimiento;
    }

    private static void ValidarMovimiento(
        int cantidad,
        string motivo,
        Guid usuarioId)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(cantidad),
                "La cantidad debe ser mayor que cero.");

        ValidarMotivoYUsuario(motivo, usuarioId);
    }

    private static void ValidarMotivoYUsuario(
        string motivo,
        Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException(
                "El motivo es obligatorio.",
                nameof(motivo));

        if (motivo.Trim().Length > 300)
            throw new ArgumentException(
                "El motivo no puede superar los 300 caracteres.",
                nameof(motivo));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));
    }
}