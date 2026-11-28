using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IProductoRepository
{
    Task<bool> UsuarioPuedeConsultarCatalogoAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<bool> UsuarioPuedeGestionarCatalogoAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<bool> UsuarioPuedePrepararDecantsAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductoCatalogoDto>> ObtenerCatalogoAsync(
        Guid perfumeriaId,
        string? busqueda = null,
        TipoPerfume? tipo = null,
        string? familiaOlfativa = null,
        bool incluirInactivos = false,
        CancellationToken cancellationToken = default);

    Task<Producto?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid productoId,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteNombreAsync(
        Guid perfumeriaId,
        string marca,
        string nombre,
        Guid? excluirProductoId = null,
        CancellationToken cancellationToken = default);

    void Agregar(Producto producto);
}