
namespace ParfumsManager.Domain.Entities;

public class Venta
{
    private Venta()
    {
        // Constructor requerido por Entity Framework Core.
    }

    public Venta(
        Guid perfumeriaId,
        Guid usuarioId)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException("La perfumería es obligatoria.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El usuario es obligatorio.");

        Id = Guid.NewGuid();
        PerfumeriaId = perfumeriaId;
        UsuarioId = usuarioId;

        FechaVenta = DateTimeOffset.UtcNow;

        Subtotal = 0;
        DescuentoTotal = 0;
        Total = 0;

        Detalles = new List<VentaDetalle>();
    }

    public Guid Id { get; private set; }

    public Guid PerfumeriaId { get; private set; }

    public Guid UsuarioId { get; private set; }

    public DateTimeOffset FechaVenta { get; private set; }

    public decimal Subtotal { get; private set; }

    public decimal DescuentoTotal { get; private set; }

    public decimal Total { get; private set; }

    public Perfumeria Perfumeria { get; private set; } = null!;

    public ICollection<VentaDetalle> Detalles { get; private set; }
        = new List<VentaDetalle>();

    public VentaDetalle AgregarDetalle(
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
        decimal descuentoUnitario = 0)
    {
        var detalle = new VentaDetalle(
            productoId,
            presentacionId,
            marca,
            nombreProducto,
            tipoPerfume,
            concentracion,
            tipoPresentacion,
            volumenMl,
            cantidad,
            precioUnitario,
            descuentoUnitario);

        Detalles.Add(detalle);

        RecalcularTotales();

        return detalle;
    }

    private void RecalcularTotales()
    {
        Subtotal = Detalles.Sum(x => x.Subtotal);

        Total = Detalles.Sum(x => x.Total);

        DescuentoTotal = Subtotal - Total;
    }
}
