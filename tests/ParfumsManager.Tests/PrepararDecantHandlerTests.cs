
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Abstractions.Persistence.BotellasAbiertas;
using ParfumsManager.Application.Abstractions.Persistence.Inventario;
using ParfumsManager.Application.Abstractions.Persistence.Productos;
using ParfumsManager.Application.Features.Inventario.Commands.PrepararDecant;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Tests;

public class PrepararDecantHandlerTests
{
    private static readonly Guid PerfumeriaId = Guid.NewGuid();
    private static readonly Guid UsuarioId = Guid.NewGuid();

    private static ContextoPrueba CrearContexto()
    {
        var producto = new Producto(
            PerfumeriaId,
            "Maison Alhambra",
            "Kismet Angel",
            TipoPerfume.Arabe,
            "Eau de Parfum");

        var presentacion = producto.AgregarPresentacion(
            TipoPresentacion.Decant,
            5m,
            25000m);

        var inventario = presentacion.InventarioDecant!;

        EstablecerPropiedadPrivada(
            presentacion,
            nameof(ProductoPresentacion.Producto),
            producto);

        EstablecerPropiedadPrivada(
            inventario,
            nameof(InventarioDecant.Presentacion),
            presentacion);

        return new ContextoPrueba(
            producto,
            presentacion,
            inventario);
    }

    private static BotellaAbierta CrearBotella(
        Guid productoId,
        decimal volumenDisponible)
    {
        var botella = BotellaAbierta.Crear(
            PerfumeriaId,
            productoId,
            Guid.NewGuid(),
            100m,
            UsuarioId);

        if (volumenDisponible < 100m)
        {
            botella.AjustarVolumen(
                volumenDisponible,
                "Ajuste para prueba automatizada",
                UsuarioId);
        }

        return botella;
    }

    private static PrepararDecantCommand CrearComando(
        Guid presentacionId,
        int unidades = 2,
        Guid? botellaId = null)
    {
        return new PrepararDecantCommand(
            PerfumeriaId,
            presentacionId,
            unidades,
            UsuarioId,
            botellaId);
    }

    private static void EstablecerPropiedadPrivada(
        object entidad,
        string nombrePropiedad,
        object valor)
    {
        var propiedad = entidad.GetType().GetProperty(nombrePropiedad);

        Assert.NotNull(propiedad);

        propiedad!.SetValue(entidad, valor);
    }

    [Fact]
    public async Task HandleAsync_DatosValidos_SeleccionaBotellaConMenorVolumenSuficiente()
    {
        var contexto = CrearContexto();

        var botellaMayor = CrearBotella(
            contexto.Producto.Id,
            80m);

        var botellaMenor = CrearBotella(
            contexto.Producto.Id,
            60m);

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = true
        };

        var inventario = new InventarioRepositoryFake
        {
            Inventario = contexto.Inventario
        };

        var botellas = new BotellaRepositoryFake();

        botellas.Botellas.Add(botellaMayor);
        botellas.Botellas.Add(botellaMenor);

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            inventario,
            botellas,
            unitOfWork);

        var resultado = await handler.HandleAsync(
            CrearComando(contexto.Presentacion.Id));

        Assert.Equal(botellaMenor.Id, resultado.BotellaAbiertaId);
        Assert.Equal(2, resultado.UnidadesPreparadas);
        Assert.Equal(5m, resultado.VolumenPorUnidadMl);
        Assert.Equal(10m, resultado.VolumenTotalConsumidoMl);

        Assert.Equal(50m, botellaMenor.VolumenDisponibleMl);
        Assert.Equal(80m, botellaMayor.VolumenDisponibleMl);

        Assert.Equal(2, contexto.Inventario.UnidadesDisponibles);
        Assert.Single(contexto.Inventario.Preparaciones);
        Assert.Single(contexto.Inventario.Movimientos);

        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.True(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_AdministradorSeleccionaBotella_UtilizaLaSeleccionada()
    {
        var contexto = CrearContexto();

        var botellaMenor = CrearBotella(
            contexto.Producto.Id,
            60m);

        var botellaSeleccionada = CrearBotella(
            contexto.Producto.Id,
            80m);

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = true,
            PuedeGestionar = true
        };

        var inventario = new InventarioRepositoryFake
        {
            Inventario = contexto.Inventario
        };

        var botellas = new BotellaRepositoryFake();

        botellas.Botellas.Add(botellaMenor);
        botellas.Botellas.Add(botellaSeleccionada);

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            inventario,
            botellas,
            unitOfWork);

        var resultado = await handler.HandleAsync(
            CrearComando(
                contexto.Presentacion.Id,
                2,
                botellaSeleccionada.Id));

        Assert.Equal(
            botellaSeleccionada.Id,
            resultado.BotellaAbiertaId);

        Assert.Equal(70m, botellaSeleccionada.VolumenDisponibleMl);
        Assert.Equal(60m, botellaMenor.VolumenDisponibleMl);

        Assert.True(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_VendedorSeleccionaBotellaManualmente_LanzaExcepcion()
    {
        var contexto = CrearContexto();

        var botella = CrearBotella(
            contexto.Producto.Id,
            100m);

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = true,
            PuedeGestionar = false
        };

        var inventario = new InventarioRepositoryFake
        {
            Inventario = contexto.Inventario
        };

        var botellas = new BotellaRepositoryFake();
        botellas.Botellas.Add(botella);

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            inventario,
            botellas,
            unitOfWork);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(
                CrearComando(
                    contexto.Presentacion.Id,
                    2,
                    botella.Id)));

        Assert.Equal(100m, botella.VolumenDisponibleMl);
        Assert.Equal(0, contexto.Inventario.UnidadesDisponibles);

        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_SinVolumenSuficiente_LanzaExcepcion()
    {
        var contexto = CrearContexto();

        var botella = CrearBotella(
            contexto.Producto.Id,
            5m);

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = true
        };

        var inventario = new InventarioRepositoryFake
        {
            Inventario = contexto.Inventario
        };

        var botellas = new BotellaRepositoryFake();
        botellas.Botellas.Add(botella);

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            inventario,
            botellas,
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(
                CrearComando(contexto.Presentacion.Id)));

        Assert.Equal(5m, botella.VolumenDisponibleMl);
        Assert.Equal(0, contexto.Inventario.UnidadesDisponibles);

        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_BotellaDeOtroProducto_NoPermiteSeleccionarla()
    {
        var contexto = CrearContexto();

        var otroProducto = new Producto(
            PerfumeriaId,
            "Dior",
            "Sauvage",
            TipoPerfume.Designer,
            "Eau de Parfum");

        var botellaAjena = CrearBotella(
            otroProducto.Id,
            100m);

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = true,
            PuedeGestionar = true
        };

        var inventario = new InventarioRepositoryFake
        {
            Inventario = contexto.Inventario
        };

        var botellas = new BotellaRepositoryFake();
        botellas.Botellas.Add(botellaAjena);

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            inventario,
            botellas,
            unitOfWork);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.HandleAsync(
                CrearComando(
                    contexto.Presentacion.Id,
                    2,
                    botellaAjena.Id)));

        Assert.Equal(100m, botellaAjena.VolumenDisponibleMl);
        Assert.Equal(0, contexto.Inventario.UnidadesDisponibles);

        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_CantidadCero_LanzaExcepcion()
    {
        var contexto = CrearContexto();

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = true
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            new InventarioRepositoryFake(),
            new BotellaRepositoryFake(),
            unitOfWork);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => handler.HandleAsync(
                CrearComando(
                    contexto.Presentacion.Id,
                    0)));

        Assert.False(unitOfWork.TransaccionIniciada);
    }

    [Fact]
    public async Task HandleAsync_SinPermisosParaPreparar_LanzaExcepcion()
    {
        var contexto = CrearContexto();

        var productos = new ProductoRepositoryFake
        {
            PuedePreparar = false
        };

        var unitOfWork = new UnitOfWorkFake();

        var handler = CrearHandler(
            productos,
            new InventarioRepositoryFake
            {
                Inventario = contexto.Inventario
            },
            new BotellaRepositoryFake(),
            unitOfWork);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.HandleAsync(
                CrearComando(contexto.Presentacion.Id)));

        Assert.False(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
    }

    private static PrepararDecantHandler CrearHandler(
        ProductoRepositoryFake productos,
        InventarioRepositoryFake inventario,
        BotellaRepositoryFake botellas,
        UnitOfWorkFake unitOfWork)
    {
        return new PrepararDecantHandler(
            productos,
            inventario,
            botellas,
            unitOfWork);
    }

    private sealed record ContextoPrueba(
        Producto Producto,
        ProductoPresentacion Presentacion,
        InventarioDecant Inventario);

    private sealed class ProductoRepositoryFake : IProductoRepository
    {
        public bool PuedePreparar { get; set; }

        public bool PuedeGestionar { get; set; }

        public Task<bool> UsuarioPuedePrepararDecantsAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(PuedePreparar);
        }

        public Task<bool> UsuarioPuedeGestionarCatalogoAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(PuedeGestionar);
        }

        public Task<bool> UsuarioPuedeConsultarCatalogoAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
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
            return Task.FromResult(false);
        }

        public void Agregar(Producto producto)
        {
        }
    }

    private sealed class InventarioRepositoryFake : IInventarioRepository
    {
        public InventarioDecant? Inventario { get; set; }

        public Task<InventarioDecant?> ObtenerDecantPorPresentacionAsync(
            Guid perfumeriaId,
            Guid presentacionDecantId,
            CancellationToken cancellationToken = default)
        {
            if (Inventario?.PresentacionId != presentacionDecantId)
            {
                return Task.FromResult<InventarioDecant?>(null);
            }

            return Task.FromResult<InventarioDecant?>(Inventario);
        }

        public Task<InventarioProducto?> ObtenerPorPresentacionAsync(
            Guid perfumeriaId,
            Guid presentacionId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<InventarioProducto?>(null);
        }

        public Task<IReadOnlyList<InventarioPresentacionDto>> ObtenerInventarioAsync(
            Guid perfumeriaId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<InventarioPresentacionDto>>(
                Array.Empty<InventarioPresentacionDto>());
        }

        public Task BloquearInventariosProductoAsync(
            IReadOnlyCollection<Guid> presentacionIds,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task BloquearInventariosDecantAsync(
            IReadOnlyCollection<Guid> presentacionIds,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class BotellaRepositoryFake : IBotellaAbiertaRepository
    {
        public List<BotellaAbierta> Botellas { get; } = new();

        public Task<IReadOnlyList<BotellaAbierta>> ObtenerDisponiblesPorProductoAsync(
            Guid perfumeriaId,
            Guid productoId,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<BotellaAbierta> resultado = Botellas
                .Where(x =>
                    x.PerfumeriaId == perfumeriaId &&
                    x.ProductoId == productoId &&
                    x.VolumenDisponibleMl > 0)
                .ToList();

            return Task.FromResult(resultado);
        }

        public Task<IReadOnlyList<BotellaAbierta>> ObtenerPorPerfumeriaAsync(
            Guid perfumeriaId,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<BotellaAbierta> resultado = Botellas
                .Where(x => x.PerfumeriaId == perfumeriaId)
                .ToList();

            return Task.FromResult(resultado);
        }

        public Task<BotellaAbierta?> ObtenerPorIdConHistorialAsync(
            Guid perfumeriaId,
            Guid botellaAbiertaId,
            CancellationToken cancellationToken = default)
        {
            var botella = Botellas.FirstOrDefault(x =>
                x.PerfumeriaId == perfumeriaId &&
                x.Id == botellaAbiertaId);

            return Task.FromResult(botella);
        }

        public void Agregar(BotellaAbierta botella)
        {
            Botellas.Add(botella);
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

