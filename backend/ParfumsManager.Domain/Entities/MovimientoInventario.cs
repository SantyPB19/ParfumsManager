using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

/// <summary>
/// Registro inmutable de una entrada, salida o ajuste de frascos completos.
/// </summary>
public class MovimientoInventario
{
    private MovimientoInventario()
    {
        // Constructor requerido por Entity Framework Core.
    }

    internal MovimientoInventario(
        Guid inventarioProductoId,
        TipoMovimientoInventario tipo,
        int cantidad,
        int unidadesAnteriores,
        int unidadesResultantes,
        string motivo,
        Guid usuarioId)
    {
        if (inventarioProductoId == Guid.Empty)
            throw new ArgumentException("El inventario es obligatorio.", nameof(inventarioProductoId));
        if (!Enum.IsDefined(tipo))
            throw new ArgumentException("El tipo de movimiento no es válido.", nameof(tipo));
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad));
        if (unidadesAnteriores < 0 || unidadesResultantes < 0)
            throw new ArgumentOutOfRangeException(nameof(unidadesResultantes));
        if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length > 300)
            throw new ArgumentException("El motivo es obligatorio y no puede superar los 300 caracteres.", nameof(motivo));
        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El usuario responsable es obligatorio.", nameof(usuarioId));

        Id = Guid.NewGuid();
        InventarioProductoId = inventarioProductoId;
        Tipo = tipo;
        Cantidad = cantidad;
        UnidadesAnteriores = unidadesAnteriores;
        UnidadesResultantes = unidadesResultantes;
        Motivo = motivo.Trim();
        UsuarioId = usuarioId;
        Fecha = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid InventarioProductoId { get; private set; }
    public TipoMovimientoInventario Tipo { get; private set; }
    public int Cantidad { get; private set; }
    public int UnidadesAnteriores { get; private set; }
    public int UnidadesResultantes { get; private set; }
    public string Motivo { get; private set; } = string.Empty;
    public Guid UsuarioId { get; private set; }
    public DateTimeOffset Fecha { get; private set; }

    public InventarioProducto InventarioProducto { get; private set; } = null!;
}
