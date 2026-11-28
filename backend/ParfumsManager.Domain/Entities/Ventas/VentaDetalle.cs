
namespace ParfumsManager.Domain.Entities;

public class VentaDetalle
{
    private VentaDetalle()
    {
        // Constructor requerido por Entity Framework Core.
    }

    internal VentaDetalle(
        Guid productoId,
        Guid presentacionId,
        string marca,
        string nombreProducto,
        string tipoPerfume,
        string concentracion,
        string tipoPresentacion,
        decimal volumenMl,
        int cantidad,
        decimal precioUnitario,
        decimal descuentoUnitario)
    {
        if (productoId == Guid.Empty)
            throw new ArgumentException("El producto es obligatorio.");

        if (presentacionId == Guid.Empty)
            throw new ArgumentException("La presentación es obligatoria.");

        if (string.IsNullOrWhiteSpace(marca))
            throw new ArgumentException("La marca es obligatoria.");

        if (string.IsNullOrWhiteSpace(nombreProducto))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (cantidad <= 0)
            throw new ArgumentException("La cantidad debe ser mayor que cero.");

        if (volumenMl <= 0)
            throw new ArgumentException("El volumen debe ser mayor que cero.");

        if (precioUnitario < 0)
            throw new ArgumentException("El precio no puede ser negativo.");

        if (descuentoUnitario < 0 || descuentoUnitario > precioUnitario)
            throw new ArgumentException("El descuento unitario no es válido.");

        Id = Guid.NewGuid();

        ProductoId = productoId;
        PresentacionId = presentacionId;

        Marca = marca.Trim();
        NombreProducto = nombreProducto.Trim();
        TipoPerfume = tipoPerfume;
        Concentracion = concentracion;
        TipoPresentacion = tipoPresentacion;

        VolumenMl = volumenMl;
        Cantidad = cantidad;

        PrecioUnitario = precioUnitario;
        DescuentoUnitario = descuentoUnitario;

        Subtotal = precioUnitario * cantidad;
        Total = (precioUnitario - descuentoUnitario) * cantidad;
    }

    public Guid Id { get; private set; }

    public Guid VentaId { get; private set; }

    public Guid ProductoId { get; private set; }

    public Guid PresentacionId { get; private set; }

    // Datos históricos: no cambian aunque se actualice el catálogo.
    public string Marca { get; private set; } = string.Empty;

    public string NombreProducto { get; private set; } = string.Empty;

    public string TipoPerfume { get; private set; } = string.Empty;

    public string Concentracion { get; private set; } = string.Empty;

    public string TipoPresentacion { get; private set; } = string.Empty;

    public decimal VolumenMl { get; private set; }

    public int Cantidad { get; private set; }

    public decimal PrecioUnitario { get; private set; }

    public decimal DescuentoUnitario { get; private set; }

    public decimal Subtotal { get; private set; }

    public decimal Total { get; private set; }

    public Venta Venta { get; private set; } = null!;

    public Producto Producto { get; private set; } = null!;

    public ProductoPresentacion Presentacion { get; private set; } = null!;
}
