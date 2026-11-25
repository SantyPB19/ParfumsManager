using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands;

public sealed class CrearPerfumeriaHandler
{
    private readonly IPerfumeriaRepository _perfumerias;
    private readonly IUsuarioRepository _usuarios;
    private readonly IUnitOfWork _unitOfWork;

    public CrearPerfumeriaHandler(
        IPerfumeriaRepository perfumerias,
        IUsuarioRepository usuarios,
        IUnitOfWork unitOfWork)
    {
        _perfumerias = perfumerias;
        _usuarios = usuarios;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(
        CrearPerfumeriaCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (string.IsNullOrWhiteSpace(command.NombreComercial))
            throw new ArgumentException("El nombre comercial es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Slug))
            throw new ArgumentException("El identificador público (slug) es obligatorio.");

        if (command.UsuarioPropietarioId == Guid.Empty)
            throw new ArgumentException("El usuario propietario es obligatorio.");

        var nombre = command.NombreComercial.Trim();
        var slug = command.Slug.Trim().ToLowerInvariant();

        if (nombre.Length > 150)
            throw new ArgumentException("El nombre comercial no puede superar los 150 caracteres.");

        if (slug.Length > 160)
            throw new ArgumentException("El slug no puede superar los 160 caracteres.");

        var perfumeriaId = Guid.Empty;

        await _unitOfWork.EjecutarEnTransaccionAsync(async ct =>
        {
            var usuarioExiste = await _usuarios.ExisteActivoAsync(
                command.UsuarioPropietarioId,
                ct);

            if (!usuarioExiste)
                throw new InvalidOperationException(
                    "No existe el usuario que será propietario de la perfumería.");

            var slugExiste = await _perfumerias.ExisteSlugAsync(slug, ct);

            if (slugExiste)
                throw new InvalidOperationException(
                    "El identificador público de la perfumería ya está en uso.");

            var perfumeria = new Perfumeria(nombre, slug);

            var membresiaPropietario = new PerfumeriaUsuario(
                perfumeria.Id,
                command.UsuarioPropietarioId,
                RolPerfumeria.Propietario,
                esPropietario: true);

            perfumeria.Usuarios.Add(membresiaPropietario);

            _perfumerias.Agregar(perfumeria);

            perfumeriaId = perfumeria.Id;
        }, cancellationToken);

        return perfumeriaId;
    }
}