
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Application.Features.Productos.Queries.ObtenerCatalogo;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Tests;

public class ObtenerCatalogoHandlerTests
{
    private static readonly Guid PerfumeriaId = Guid.NewGuid();
    private static readonly Guid UsuarioId = Guid.NewGuid();

    [Fact]
    public async Task HandleAsync_UsuarioAutorizado_DevuelveCatalogo()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeConsultar = true
        };

        var handler = new ObtenerCatalogoHandler(repositorio);

        var query = CrearConsulta();

        var resultado = await handler.HandleAsync(query);

        Assert.Empty(resultado);
        Assert.Equal(1, repositorio.LlamadasObtenerCatalogo);
        Assert.Equal(PerfumeriaId, repositorio.UltimaPerfumeriaId);
    }

    [Fact]
    public async Task HandleAsync_SinPermisos_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeConsultar = false
        };

        var handler = new ObtenerCatalogoHandler(repositorio);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(CrearConsulta()));

        Assert.Equal(0, repositorio.LlamadasObtenerCatalogo);
    }

    [Fact]
    public async Task HandleAsync_IncluirInactivosSinPermisosDeGestion_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeConsultar = true,
            PuedeGestionar = false
        };

        var handler = new ObtenerCatalogoHandler(repositorio);

        var query = CrearConsulta() with
        {
            IncluirInactivos = true
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(query));

        Assert.Equal(0, repositorio.LlamadasObtenerCatalogo);
        Assert.Equal(1, repositorio.LlamadasPermisoGestion);
    }

    [Fact]
    public async Task HandleAsync_IncluirInactivosConPermisos_DevuelveCatalogo()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeConsultar = true,
            PuedeGestionar = true
        };

        var handler = new ObtenerCatalogoHandler(repositorio);

        var query = CrearConsulta() with
        {
            IncluirInactivos = true
        };

        var resultado = await handler.HandleAsync(query);

        Assert.Empty(resultado);
        Assert.Equal(1, repositorio.LlamadasPermisoGestion);
        Assert.Equal(1, repositorio.LlamadasObtenerCatalogo);
        Assert.True(repositorio.UltimoIncluirInactivos);
    }

    [Fact]
    public async Task HandleAsync_IdentificadorVacio_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake();

        var handler = new ObtenerCatalogoHandler(repositorio);

        var query = CrearConsulta() with
        {
            PerfumeriaId = Guid.Empty
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(query));

        Assert.Equal(0, repositorio.LlamadasPermisoConsulta);
    }

    [Fact]
    public async Task HandleAsync_TipoInvalido_LanzaExcepcion()
    {
        var repositorio = new ProductoRepositoryFake();

        var handler = new ObtenerCatalogoHandler(repositorio);

        var query = CrearConsulta() with
        {
            Tipo = (TipoPerfume)999
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(query));

        Assert.Equal(0, repositorio.LlamadasPermisoConsulta);
    }

    [Fact]
    public async Task HandleAsync_ConFiltros_EnviaFiltrosAlRepositorio()
    {
        var repositorio = new ProductoRepositoryFake
        {
            PuedeConsultar = true
        };

        var handler = new ObtenerCatalogoHandler(repositorio);

        var query = CrearConsulta() with
        {
            Busqueda = "Sauvage",
            Tipo = TipoPerfume.Designer,
            FamiliaOlfativa = "Amaderada"
        };

        await handler.HandleAsync(query);

        Assert.Equal("Sauvage", repositorio.UltimaBusqueda);
        Assert.Equal(TipoPerfume.Designer, repositorio.UltimoTipo);
        Assert.Equal("Amaderada", repositorio.UltimaFamiliaOlfativa);
        Assert.Equal(PerfumeriaId, repositorio.UltimaPerfumeriaId);
    }

    private static ObtenerCatalogoQuery CrearConsulta()
    {
        return new ObtenerCatalogoQuery(
            PerfumeriaId,
            UsuarioId);
    }

    private sealed class ProductoRepositoryFake : IProductoRepository
    {
        public bool PuedeConsultar { get; set; }

        public bool PuedeGestionar { get; set; }

        public int LlamadasPermisoConsulta { get; private set; }

        public int LlamadasPermisoGestion { get; private set; }

        public int LlamadasObtenerCatalogo { get; private set; }

        public Guid UltimaPerfumeriaId { get; private set; }

        public string? UltimaBusqueda { get; private set; }

        public TipoPerfume? UltimoTipo { get; private set; }

        public string? UltimaFamiliaOlfativa { get; private set; }

        public bool UltimoIncluirInactivos { get; private set; }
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
            LlamadasPermisoConsulta++;

            return Task.FromResult(PuedeConsultar);
        }

        public Task<bool> UsuarioPuedeGestionarCatalogoAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            LlamadasPermisoGestion++;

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
            LlamadasObtenerCatalogo++;

            UltimaPerfumeriaId = perfumeriaId;
            UltimaBusqueda = busqueda;
            UltimoTipo = tipo;
            UltimaFamiliaOlfativa = familiaOlfativa;
            UltimoIncluirInactivos = incluirInactivos;

            return Task.FromResult<IReadOnlyList<ProductoCatalogoDto>>(
                Array.Empty<ProductoCatalogoDto>());
        }

        public Task<ParfumsManager.Domain.Entities.Producto?> ObtenerPorIdAsync(
            Guid perfumeriaId,
            Guid productoId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<ParfumsManager.Domain.Entities.Producto?>(null);
        }

        public Task<bool> ExisteNombreAsync(
            Guid perfumeriaId,
            string marca,
            string nombre,
            Guid? excluirProductoId = null,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
        }

        public void Agregar(ParfumsManager.Domain.Entities.Producto producto)
        {
        }
    }
}

