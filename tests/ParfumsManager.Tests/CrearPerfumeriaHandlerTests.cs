
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Application.Features.Perfumerias.Commands;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Tests;

public class CrearPerfumeriaHandlerTests
{
    private static readonly Guid UsuarioId = Guid.NewGuid();

    private static CrearPerfumeriaCommand CrearComando()
    {
        return new CrearPerfumeriaCommand(
            " Mi Perfumería ",
            " Mi-Perfumeria ",
            UsuarioId);
    }

    [Fact]
    public async Task HandleAsync_DatosValidos_CreaPerfumeriaYAsignaPropietario()
    {
        var perfumerias = new PerfumeriaRepositoryFake();
        var usuarios = new UsuarioRepositoryFake
        {
            ExisteActivo = true
        };
        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearPerfumeriaHandler(
            perfumerias,
            usuarios,
            unitOfWork);

        var resultado = await handler.HandleAsync(CrearComando());

        Assert.NotEqual(Guid.Empty, resultado);
        Assert.NotNull(perfumerias.Perfumeria);

        var perfumeria = perfumerias.Perfumeria;

        Assert.Equal(resultado, perfumeria.Id);
        Assert.Equal("Mi Perfumería", perfumeria.NombreComercial);
        Assert.Equal("mi-perfumeria", perfumeria.Slug);
        Assert.True(perfumeria.Activa);

        var membresia = Assert.Single(perfumeria.Usuarios);

        Assert.Equal(resultado, membresia.PerfumeriaId);
        Assert.Equal(UsuarioId, membresia.UsuarioId);
        Assert.Equal(RolPerfumeria.Propietario, membresia.Rol);
        Assert.True(membresia.EsPropietario);
        Assert.Equal(EstadoMembresia.Activa, membresia.Estado);

        Assert.True(usuarios.ConsultaRealizada);
        Assert.True(perfumerias.ConsultaSlugRealizada);
        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.True(unitOfWork.TransaccionConfirmada);
    }

    [Fact]
    public async Task HandleAsync_UsuarioInactivo_LanzaExcepcion()
    {
        var perfumerias = new PerfumeriaRepositoryFake();
        var usuarios = new UsuarioRepositoryFake
        {
            ExisteActivo = false
        };
        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearPerfumeriaHandler(
            perfumerias,
            usuarios,
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(CrearComando()));

        Assert.Null(perfumerias.Perfumeria);
        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
        Assert.True(unitOfWork.TransaccionFallida);
    }

    [Fact]
    public async Task HandleAsync_SlugDuplicado_LanzaExcepcion()
    {
        var perfumerias = new PerfumeriaRepositoryFake
        {
            SlugExiste = true
        };
        var usuarios = new UsuarioRepositoryFake
        {
            ExisteActivo = true
        };
        var unitOfWork = new UnitOfWorkFake();

        var handler = new CrearPerfumeriaHandler(
            perfumerias,
            usuarios,
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(CrearComando()));

        Assert.Null(perfumerias.Perfumeria);
        Assert.True(unitOfWork.TransaccionIniciada);
        Assert.False(unitOfWork.TransaccionConfirmada);
        Assert.True(unitOfWork.TransaccionFallida);
    }

    [Fact]
    public async Task HandleAsync_NombreVacio_LanzaExcepcion()
    {
        var handler = CrearHandler(
            new PerfumeriaRepositoryFake(),
            new UsuarioRepositoryFake { ExisteActivo = true },
            new UnitOfWorkFake());

        var comando = CrearComando() with
        {
            NombreComercial = " "
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(comando));
    }

    [Fact]
    public async Task HandleAsync_SlugVacio_LanzaExcepcion()
    {
        var handler = CrearHandler(
            new PerfumeriaRepositoryFake(),
            new UsuarioRepositoryFake { ExisteActivo = true },
            new UnitOfWorkFake());

        var comando = CrearComando() with
        {
            Slug = " "
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(comando));
    }

    [Fact]
    public async Task HandleAsync_UsuarioPropietarioVacio_LanzaExcepcion()
    {
        var handler = CrearHandler(
            new PerfumeriaRepositoryFake(),
            new UsuarioRepositoryFake { ExisteActivo = true },
            new UnitOfWorkFake());

        var comando = CrearComando() with
        {
            UsuarioPropietarioId = Guid.Empty
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(comando));
    }

    private static CrearPerfumeriaHandler CrearHandler(
        IPerfumeriaRepository perfumerias,
        IUsuarioRepository usuarios,
        IUnitOfWork unitOfWork)
    {
        return new CrearPerfumeriaHandler(
            perfumerias,
            usuarios,
            unitOfWork);
    }

    private sealed class PerfumeriaRepositoryFake : IPerfumeriaRepository
    {
        public Perfumeria? Perfumeria { get; private set; }

        public bool SlugExiste { get; set; }

        public bool ConsultaSlugRealizada { get; private set; }

        public Task<bool> ExisteSlugAsync(
            string slug,
            CancellationToken cancellationToken = default)
        {
            ConsultaSlugRealizada = true;
            return Task.FromResult(SlugExiste);
        }

        public Task<IReadOnlyList<PerfumeriaMembresiaDto>> ObtenerPorUsuarioAsync(
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<PerfumeriaMembresiaDto>>(
                Array.Empty<PerfumeriaMembresiaDto>());
        }

        public Task<IReadOnlyList<MiembroPerfumeriaDto>> ObtenerMiembrosAsync(
            Guid perfumeriaId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<MiembroPerfumeriaDto>>(
                Array.Empty<MiembroPerfumeriaDto>());
        }

        public Task<bool> UsuarioPuedeGestionarMiembrosAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
        }

        public Task<bool> UsuarioPuedeGestionarMembresiaAsync(
            Guid perfumeriaId,
            Guid usuarioSolicitanteId,
            Guid usuarioObjetivoId,
            RolPerfumeria? nuevoRol = null,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(false);
        }

        public Task<PerfumeriaUsuario?> ObtenerMembresiaAsync(
            Guid perfumeriaId,
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<PerfumeriaUsuario?>(null);
        }

        public void Agregar(Perfumeria perfumeria)
        {
            Perfumeria = perfumeria;
        }
    }

    private sealed class UsuarioRepositoryFake : IUsuarioRepository
    {
        public bool ExisteActivo { get; set; }

        public bool ConsultaRealizada { get; private set; }

        public Task<bool> ExisteActivoAsync(
            Guid usuarioId,
            CancellationToken cancellationToken = default)
        {
            ConsultaRealizada = true;
            return Task.FromResult(ExisteActivo);
        }
    }

    private sealed class UnitOfWorkFake : IUnitOfWork
    {
        public bool TransaccionIniciada { get; private set; }

        public bool TransaccionConfirmada { get; private set; }

        public bool TransaccionFallida { get; private set; }

        public async Task EjecutarEnTransaccionAsync(
            Func<CancellationToken, Task> operacion,
            CancellationToken cancellationToken = default)
        {
            TransaccionIniciada = true;

            try
            {
                await operacion(cancellationToken);
                TransaccionConfirmada = true;
            }
            catch
            {
                TransaccionFallida = true;
                throw;
            }
        }
    }
}
