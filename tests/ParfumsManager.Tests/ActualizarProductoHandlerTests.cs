
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Application.Features.Productos.Commands.ActualizarProducto;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Tests;

public class ActualizarProductoHandlerTests
{
    private static readonly Guid PerfumeriaId = Guid.NewGuid();
    private static readonly Guid UsuarioId = Guid.NewGuid();

    private static Producto CrearProducto()
    {
        return new Producto(
            PerfumeriaId,
            "Dior",
            "Sauvage",
            TipoPerfume.Designer,
            "Eau de Parfum");
    }

    private static ActualizarProductoCommand CrearComando(
        Guid productoId)
    {
        return new ActualizarProductoCommand(
            PerfumeriaId,
            productoId,
            UsuarioId,
            "Dior",
            "Sauvage Elixir",
            TipoPerfume.Designer,
            "Parfum",
            "Nueva descripciÃ³n",
            "Amaderada",
            new[]
            {
                new ActualizarProductoNotaDto(
                    null,
                    "Canela",
                    EtapaNotaOlfativa.Salida)
            },
            new[]
            {
                new ActualizarProductoPresentacionDto(
                    null,
                    TipoPresentacion.Decant,
                    5m,
                    25000m,
                    true)
            });
    }

    [Fact]
    public async Task HandleAsync_DatosValidos_ActualizaProducto()
    {
        var producto = CrearProducto();

        var repositorio = new ProductoRepositoryFake
        {
            Producto = producto,
            PuedeGestionar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new ActualizarProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando(producto.Id);

        var resultado = await handler.HandleAsync(comando);

        Assert.Equal(producto.Id, resultado);
        Assert.Equal("Dior", producto.Marca);
        Assert.Equal("Sauvage Elixir", producto.Nombre);
        Assert.Equal(TipoPerfume.Designer, producto.Tipo);
        Assert.Equal("Parfum", producto.Concentracion);
        Assert.Equal("Nueva descripciÃ³n", producto.Descripcion);
        Assert.Equal("Amaderada", producto.FamiliaOlfativa);

        Assert.Single(producto.NotasOlfativas);
        Assert.Equal("Canela", producto.NotasOlfativas.First().Nombre);

        Assert.Single(producto.Presentaciones);
        Assert.Equal(
            TipoPresentacion.Decant,
            producto.Presentaciones.First().Tipo);
        Assert.Equal(5m, producto.Presentaciones.First().VolumenMl);
        Assert.Equal(25000m, producto.Presentaciones.First().PrecioVenta);

        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.True(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_SinPermisos_LanzaExcepcion()
    {
        var producto = CrearProducto();

        var repositorio = new ProductoRepositoryFake
        {
            Producto = producto,
            PuedeGestionar = false
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new ActualizarProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando(producto.Id);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(comando));

        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
        Assert.Equal("Sauvage", producto.Nombre);
    }

    [Fact]
    public async Task HandleAsync_ProductoInexistente_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            Producto = null,
            PuedeGestionar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new ActualizarProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando(Guid.NewGuid());

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.HandleAsync(comando));

        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_NombreDuplicado_LanzaExcepcion()
    {
        var producto = CrearProducto();

        var repositorio = new ProductoRepositoryFake
        {
            Producto = producto,
            PuedeGestionar = true,
            NombreExiste = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new ActualizarProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando(producto.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(comando));

        Assert.Equal("Sauvage", producto.Nombre);
        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    private sealed class ProductoRepositoryFake : IProductoRepository
    {
        public Producto? Producto { get; set; }

        public bool PuedeGestionar { get; set; }

        public bool NombreExiste { get; set; }
        public Task<bool> UsuarioPuedePrepararDecantsAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
        }


        public Task<bool> UsuarioPuedeConsultarCatalogoAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
        }

        public Task<bool> UsuarioPuedeGestionarCatalogoAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(PuedeGestionar);
        }

        public Task<IReadOnlyList<ProductoCatalogoDto>> ObtenerCatalogoAsync(
            Guid perfumeriaId,
            string? busqueda = null,
            TipoPerfume? tipo = null,
            string? familiaOlfativa = null,
            bool incluirInactivos = false,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<ProductoCatalogoDto>>(
                Array.Empty<ProductoCatalogoDto>());
        }

        public Task<Producto?> ObtenerPorIdAsync(
            Guid perfumeriaId,
            Guid productoId,
            CancellationToken cancellationToken = default)
        {
            if (Producto is null ||
                Producto.PerfumeriaId != perfumeriaId ||
                Producto.Id != productoId)
            {
                return Task.FromResult<Producto?>(null);
            }

            return Task.FromResult<Producto?>(Producto);
        }

        public Task<bool> ExisteNombreAsync(
            Guid perfumeriaId,
            string marca,
            string nombre,
            Guid? excluirProductoId = null,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(NombreExiste);
        }

        public void Agregar(Producto producto)
        {
            Producto = producto;
        }
    }

    private sealed class UnitOfWorkFake : IUnitOfWork
    {
        public bool TransaccionIniciada { get; private set; }

        public bool TransaccionConfirmada { get; private set; }

        public async Task EjecutarEnTransaccionAsync(
            Func<CancellationToken, Task> operacion,
            CancellationToken cancellationToken = default)
        {
            TransaccionIniciada = true;

            await operacion(cancellationToken);

            TransaccionConfirmada = true;
        }
    }
}

