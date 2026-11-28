using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class MovimientoInventarioDecant
{
    private MovimientoInventarioDecant()
    {
    }

    internal MovimientoInventarioDecant(
        Guid inventarioDecantId,
        TipoMovimientoInventarioDecant tipo,
        int cantidad,
        int unidadesAnteriores,
        int unidadesResultantes,
        string motivo,
        Guid usuarioId,
        Guid? preparacionId)
    {
        if (inventarioDecantId == Guid.Empty)
            throw new ArgumentException(
                "El inventario es obligatorio.",
                nameof(inventarioDecantId));

        if (!Enum.IsDefined(tipo))
            throw new ArgumentException(
                "El tipo de movimiento no es válido.",
                nameof(tipo));

        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(cantidad));

        if (unidadesAnteriores < 0 || unidadesResultantes < 0)
            throw new ArgumentOutOfRangeException(
                nameof(unidadesResultantes));

        if (string.IsNullOrWhiteSpace(motivo) ||
            motivo.Trim().Length > 300)
            throw new ArgumentException(
                "El motivo es obligatorio y no puede superar los 300 caracteres.",
                nameof(motivo));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));

        if (tipo == TipoMovimientoInventarioDecant.Preparacion &&
            preparacionId == null)
            throw new ArgumentException(
                "Una preparación debe estar vinculada a su registro.");

        Id = Guid.NewGuid();
        InventarioDecantId = inventarioDecantId;
        Tipo = tipo;
        Cantidad = cantidad;
        UnidadesAnteriores = unidadesAnteriores;
        UnidadesResultantes = unidadesResultantes;
        Motivo = motivo.Trim();
        UsuarioId = usuarioId;
        PreparacionId = preparacionId;
        Fecha = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid InventarioDecantId { get; private set; }

    public TipoMovimientoInventarioDecant Tipo { get; private set; }

    public int Cantidad { get; private set; }

    public int UnidadesAnteriores { get; private set; }

    public int UnidadesResultantes { get; private set; }

    public string Motivo { get; private set; } = string.Empty;

    public Guid UsuarioId { get; private set; }

    public Guid? PreparacionId { get; private set; }

    public DateTimeOffset Fecha { get; private set; }

    public InventarioDecant InventarioDecant { get; private set; } = null!;

    public PreparacionDecant? Preparacion { get; private set; }
}