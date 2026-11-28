
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Application.Features.Productos.Commands.CrearProducto;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Tests;

public class CrearProductoHandlerTests
{
    private static readonly Guid PerfumeriaId = Guid.NewGuid();
    private static readonly Guid UsuarioId = Guid.NewGuid();

    private static CrearProductoCommand CrearComando()
    {
        return new CrearProductoCommand(
            PerfumeriaId,
            UsuarioId,
            " Dior ",
            " Sauvage ",
            TipoPerfume.Designer,
            " Eau de Parfum ",
            "Perfume masculino",
            "Amaderada",
            new[]
            {
                new CrearProductoNotaDto(
                    "Bergamota",
                    EtapaNotaOlfativa.Salida)
            },
            new[]
            {
                new CrearProductoPresentacionDto(
                    TipoPresentacion.Decant,
                    5m,
                    25000m)
            });
    }

    [Fact]
    public async Task HandleAsync_DatosValidos_CreaProducto()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeGestionar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearProductoHandler(
            repositorio,
            unitOfWork);

        var resultado = await handler.HandleAsync(CrearComando());

        Assert.NotEqual(Guid.Empty, resultado);
        Assert.NotNull(repositorio.Producto);

        Assert.Equal(resultado, repositorio.Producto.Id);
        Assert.Equal(PerfumeriaId, repositorio.Producto.PerfumeriaId);
        Assert.Equal("Dior", repositorio.Producto.Marca);
        Assert.Equal("Sauvage", repositorio.Producto.Nombre);
        Assert.Equal("Eau de Parfum", repositorio.Producto.Concentracion);

        Assert.Single(repositorio.Producto.NotasOlfativas);
        Assert.Equal(
            "Bergamota",
            repositorio.Producto.NotasOlfativas.First().Nombre);

        Assert.Single(repositorio.Producto.Presentaciones);
        Assert.Equal(
            5m,
            repositorio.Producto.Presentaciones.First().VolumenMl);
        Assert.Equal(
            25000m,
            repositorio.Producto.Presentaciones.First().PrecioVenta);

        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.True(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_SinPermisos_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeGestionar = false
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearProductoHandler(
            repositorio,
            unitOfWork);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(CrearComando()));

        Assert.Null(repositorio.Producto);
        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_NombreDuplicado_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeGestionar = true,
            NombreExiste = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearProductoHandler(
            repositorio,
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(CrearComando()));

        Assert.Null(repositorio.Producto);
        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_SinPresentaciones_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeGestionar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando() with
        {
            Presentaciones = Array.Empty<CrearProductoPresentacionDto>()
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(comando));

        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.Null(repositorio.Producto);
    }

    [Fact]
    public async Task HandleAsync_PrecioNegativo_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeGestionar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando() with
        {
            Presentaciones = new[]
            {
                new CrearProductoPresentacionDto(
                    TipoPresentacion.Decant,
                    5m,
                    -100m)
            }
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(comando));

        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.Null(repositorio.Producto);
    }

    [Fact]
    public async Task HandleAsync_TipoPerfumeInvalido_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeGestionar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearProductoHandler(
            repositorio,
            unitOfWork);

        var comando = CrearComando() with
        {
            Tipo = (TipoPerfume)999
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(comando));

        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.Null(repositorio.Producto);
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
            return Task.FromResult<Producto?>(null);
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

