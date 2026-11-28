using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class ProductoPresentacion
{
    private ProductoPresentacion()
    {
    }

    internal ProductoPresentacion(
        Guid productoId,
        TipoPresentacion tipo,
        decimal volumenMl,
        decimal precioVenta)
    {
        ValidarDatos(productoId, tipo, volumenMl, precioVenta);

        Id = Guid.NewGuid();
        ProductoId = productoId;
        Tipo = tipo;
        VolumenMl = volumenMl;
        PrecioVenta = precioVenta;
        Activa = true;
        FechaCreacion = DateTimeOffset.UtcNow;

        if (tipo == TipoPresentacion.FrascoCompleto)
            Inventario = new InventarioProducto(Id);

        if (tipo == TipoPresentacion.Decant)
            InventarioDecant = new InventarioDecant(Id);
    }

    public Guid Id { get; private set; }

    public Guid ProductoId { get; private set; }

    public TipoPresentacion Tipo { get; private set; }

    public decimal VolumenMl { get; private set; }

    public decimal PrecioVenta { get; private set; }

    public bool Activa { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset? FechaActualizacion { get; private set; }

    public Producto Producto { get; private set; } = null!;

    public InventarioProducto? Inventario { get; private set; }

    public InventarioDecant? InventarioDecant { get; private set; }

    public void ActualizarPrecio(decimal precioVenta)
    {
        if (precioVenta < 0)
            throw new ArgumentException(
                "El precio de venta no puede ser negativo.",
                nameof(precioVenta));

        PrecioVenta = precioVenta;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void CambiarEstado(bool activa)
    {
        Activa = activa;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    private static void ValidarDatos(
        Guid productoId,
        TipoPresentacion tipo,
        decimal volumenMl,
        decimal precioVenta)
    {
        if (productoId == Guid.Empty)
            throw new ArgumentException(
                "El producto es obligatorio.",
                nameof(productoId));

        if (!Enum.IsDefined(tipo))
            throw new ArgumentException(
                "El tipo de presentación no es válido.",
                nameof(tipo));

        if (volumenMl <= 0)
            throw new ArgumentException(
                "El volumen debe ser mayor que cero.",
                nameof(volumenMl));

        if (precioVenta < 0)
            throw new ArgumentException(
                "El precio de venta no puede ser negativo.",
                nameof(precioVenta));
    }
}