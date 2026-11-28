namespace ParfumsManager.Domain.Entities;

public class PedidoDetalle
{
    private PedidoDetalle()
    {
    }

    public PedidoDetalle(
        Guid pedidoId,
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
        if (pedidoId == Guid.Empty)
            throw new ArgumentException("El pedido es obligatorio.");

        if (productoId == Guid.Empty)
            throw new ArgumentException("El producto es obligatorio.");

        if (presentacionId == Guid.Empty)
            throw new ArgumentException("La presentación es obligatoria.");

        if (string.IsNullOrWhiteSpace(marca))
            throw new ArgumentException("La marca es obligatoria.");

        if (string.IsNullOrWhiteSpace(nombreProducto))
            throw new ArgumentException("El nombre del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(tipoPerfume))
            throw new ArgumentException("El tipo de perfume es obligatorio.");

        if (string.IsNullOrWhiteSpace(concentracion))
            throw new ArgumentException("La concentración es obligatoria.");

        if (string.IsNullOrWhiteSpace(tipoPresentacion))
            throw new ArgumentException("El tipo de presentación es obligatorio.");

        if (volumenMl <= 0)
            throw new ArgumentOutOfRangeException(nameof(volumenMl));

        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad));

        if (precioUnitario < 0)
            throw new ArgumentOutOfRangeException(nameof(precioUnitario));

        if (descuentoUnitario < 0 || descuentoUnitario > precioUnitario)
            throw new ArgumentOutOfRangeException(nameof(descuentoUnitario));

        Id = Guid.NewGuid();
        PedidoId = pedidoId;
        ProductoId = productoId;
        PresentacionId = presentacionId;

        Marca = marca.Trim();
        NombreProducto = nombreProducto.Trim();
        TipoPerfume = tipoPerfume.Trim();
        Concentracion = concentracion.Trim();
        TipoPresentacion = tipoPresentacion.Trim();

        VolumenMl = volumenMl;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        DescuentoUnitario = descuentoUnitario;

        Subtotal = precioUnitario * cantidad;
        Total = (precioUnitario - descuentoUnitario) * cantidad;
    }

    public Guid Id { get; private set; }

    public Guid PedidoId { get; private set; }

    public Guid ProductoId { get; private set; }

    public Guid PresentacionId { get; private set; }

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

    public Pedido Pedido { get; private set; } = null!;
}