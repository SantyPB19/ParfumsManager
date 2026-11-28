namespace ParfumsManager.Domain.Entities;

public class PreparacionDecant
{
    private PreparacionDecant()
    {
    }

    internal PreparacionDecant(
        Guid botellaAbiertaId,
        Guid inventarioDecantId,
        int unidadesPreparadas,
        decimal volumenPorUnidadMl,
        Guid usuarioId)
    {
        if (botellaAbiertaId == Guid.Empty)
            throw new ArgumentException(
                "La botella abierta es obligatoria.",
                nameof(botellaAbiertaId));

        if (inventarioDecantId == Guid.Empty)
            throw new ArgumentException(
                "El inventario de decants es obligatorio.",
                nameof(inventarioDecantId));

        if (unidadesPreparadas <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(unidadesPreparadas),
                "Las unidades preparadas deben ser mayores que cero.");

        if (volumenPorUnidadMl <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(volumenPorUnidadMl),
                "El volumen por unidad debe ser mayor que cero.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));

        Id = Guid.NewGuid();
        BotellaAbiertaId = botellaAbiertaId;
        InventarioDecantId = inventarioDecantId;
        UnidadesPreparadas = unidadesPreparadas;
        VolumenPorUnidadMl = volumenPorUnidadMl;
        VolumenTotalConsumidoMl = checked(
            unidadesPreparadas * volumenPorUnidadMl);
        UsuarioId = usuarioId;
        Fecha = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid BotellaAbiertaId { get; private set; }

    public Guid InventarioDecantId { get; private set; }

    public int UnidadesPreparadas { get; private set; }

    public decimal VolumenPorUnidadMl { get; private set; }

    public decimal VolumenTotalConsumidoMl { get; private set; }

    public Guid UsuarioId { get; private set; }

    public DateTimeOffset Fecha { get; private set; }

    public BotellaAbierta BotellaAbierta { get; private set; } = null!;

    public InventarioDecant InventarioDecant { get; private set; } = null!;

    public ICollection<MovimientoInventarioDecant> MovimientosInventario
        { get; private set; } = new List<MovimientoInventarioDecant>();

    public static PreparacionDecant Crear(
        Guid botellaAbiertaId,
        Guid inventarioDecantId,
        int unidadesPreparadas,
        decimal volumenPorUnidadMl,
        Guid usuarioId)
    {
        return new PreparacionDecant(
            botellaAbiertaId,
            inventarioDecantId,
            unidadesPreparadas,
            volumenPorUnidadMl,
            usuarioId);
    }
}