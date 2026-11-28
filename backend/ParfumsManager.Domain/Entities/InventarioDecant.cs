using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class InventarioDecant
{
    private InventarioDecant()
    {
    }

    internal InventarioDecant(Guid presentacionId)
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

    public ICollection<MovimientoInventarioDecant> Movimientos { get; private set; }
        = new List<MovimientoInventarioDecant>();

    public ICollection<PreparacionDecant> Preparaciones { get; private set; }
        = new List<PreparacionDecant>();

    public MovimientoInventarioDecant RegistrarPreparacion(
        int cantidad,
        string motivo,
        Guid usuarioId,
        Guid preparacionId)
    {
        ValidarMovimiento(cantidad, motivo, usuarioId);

        if (preparacionId == Guid.Empty)
            throw new ArgumentException(
                "La preparación es obligatoria.",
                nameof(preparacionId));

        var anterior = UnidadesDisponibles;

        UnidadesDisponibles = checked(UnidadesDisponibles + cantidad);
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventarioDecant.Preparacion,
            cantidad,
            anterior,
            motivo,
            usuarioId,
            preparacionId);
    }

    public MovimientoInventarioDecant RegistrarEntrada(
        int cantidad,
        string motivo,
        Guid usuarioId)
    {
        ValidarMovimiento(cantidad, motivo, usuarioId);

        var anterior = UnidadesDisponibles;

        UnidadesDisponibles = checked(UnidadesDisponibles + cantidad);
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventarioDecant.Entrada,
            cantidad,
            anterior,
            motivo,
            usuarioId,
            null);
    }

    public MovimientoInventarioDecant RegistrarSalida(
        int cantidad,
        string motivo,
        Guid usuarioId)
    {
        ValidarMovimiento(cantidad, motivo, usuarioId);

        if (cantidad > UnidadesDisponibles)
            throw new InvalidOperationException(
                "No hay suficientes decants disponibles.");

        var anterior = UnidadesDisponibles;

        UnidadesDisponibles -= cantidad;
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventarioDecant.Salida,
            cantidad,
            anterior,
            motivo,
            usuarioId,
            null);
    }

    public MovimientoInventarioDecant AjustarExistencias(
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
                "La cantidad nueva debe ser diferente a las existencias actuales.");

        UnidadesDisponibles = unidadesNuevas;
        FechaActualizacion = DateTimeOffset.UtcNow;

        return AgregarMovimiento(
            TipoMovimientoInventarioDecant.Ajuste,
            Math.Abs(unidadesNuevas - anterior),
            anterior,
            motivo,
            usuarioId,
            null);
    }

    private MovimientoInventarioDecant AgregarMovimiento(
        TipoMovimientoInventarioDecant tipo,
        int cantidad,
        int unidadesAnteriores,
        string motivo,
        Guid usuarioId,
        Guid? preparacionId)
    {
        var movimiento = new MovimientoInventarioDecant(
            Id,
            tipo,
            cantidad,
            unidadesAnteriores,
            UnidadesDisponibles,
            motivo,
            usuarioId,
            preparacionId);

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
