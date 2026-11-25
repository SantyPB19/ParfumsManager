
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class ProductoNotaOlfativa
{
    private ProductoNotaOlfativa()
    {
        // Constructor requerido por Entity Framework Core.
    }

    internal ProductoNotaOlfativa(
        Guid productoId,
        string nombre,
        EtapaNotaOlfativa etapa)
    {
        ValidarDatos(productoId, nombre, etapa);

        Id = Guid.NewGuid();
        ProductoId = productoId;
        Nombre = nombre.Trim();
        Etapa = etapa;
    }

    public Guid Id { get; private set; }

    public Guid ProductoId { get; private set; }

    public string Nombre { get; private set; } = string.Empty;

    public EtapaNotaOlfativa Etapa { get; private set; }

    public Producto Producto { get; private set; } = null!;

    internal void Actualizar(string nombre, EtapaNotaOlfativa etapa)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException(
                "El nombre de la nota es obligatorio.",
                nameof(nombre));

        if (nombre.Trim().Length > 100)
            throw new ArgumentException(
                "El nombre de la nota no puede superar los 100 caracteres.",
                nameof(nombre));

        if (!Enum.IsDefined(etapa))
            throw new ArgumentException(
                "La etapa de la nota no es válida.",
                nameof(etapa));

        Nombre = nombre.Trim();
        Etapa = etapa;
    }

    private static void ValidarDatos(
        Guid productoId,
        string nombre,
        EtapaNotaOlfativa etapa)
    {
        if (productoId == Guid.Empty)
            throw new ArgumentException(
                "El producto es obligatorio.",
                nameof(productoId));

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException(
                "El nombre de la nota es obligatorio.",
                nameof(nombre));

        if (nombre.Trim().Length > 100)
            throw new ArgumentException(
                "El nombre de la nota no puede superar los 100 caracteres.",
                nameof(nombre));

        if (!Enum.IsDefined(etapa))
            throw new ArgumentException(
                "La etapa de la nota no es válida.",
                nameof(etapa));
    }
}
