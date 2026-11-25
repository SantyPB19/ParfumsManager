
using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public sealed class PerfumeriaRepository : IPerfumeriaRepository
{
    private readonly AppDbContext _context;

    public PerfumeriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExisteSlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return _context.Perfumerias.AnyAsync(
            p => p.Slug == slug,
            cancellationToken);
    }

    public async Task<IReadOnlyList<PerfumeriaMembresiaDto>> ObtenerPorUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El identificador del usuario es obligatorio.",
                nameof(usuarioId));

        return await _context.PerfumeriasUsuarios
            .AsNoTracking()
            .Where(m =>
                m.UsuarioId == usuarioId &&
                m.Estado == EstadoMembresia.Activa &&
                m.Perfumeria.Activa)
            .OrderBy(m => m.Perfumeria.NombreComercial)
            .Select(m => new PerfumeriaMembresiaDto(
                m.Perfumeria.Id,
                m.Perfumeria.NombreComercial,
                m.Perfumeria.Slug,
                m.Rol.ToString(),
                m.EsPropietario,
                m.Estado.ToString(),
                m.FechaIngreso
            ))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MiembroPerfumeriaDto>> ObtenerMiembrosAsync(
        Guid perfumeriaId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.",
                nameof(perfumeriaId));

        return await (
            from membresia in _context.PerfumeriasUsuarios.AsNoTracking()
            join usuario in _context.Users.AsNoTracking()
                on membresia.UsuarioId equals usuario.Id
            where membresia.PerfumeriaId == perfumeriaId
                && membresia.Estado != EstadoMembresia.Retirada
            orderby membresia.EsPropietario descending,
                usuario.NombreCompleto
            select new MiembroPerfumeriaDto(
                usuario.Id,
                usuario.NombreCompleto,
                usuario.Email!,
                membresia.Rol.ToString(),
                membresia.EsPropietario,
                membresia.Estado.ToString(),
                membresia.FechaIngreso,
                membresia.FechaActivacion
            )
        ).ToListAsync(cancellationToken);
    }

    public Task<bool> UsuarioPuedeGestionarMiembrosAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || usuarioId == Guid.Empty)
            return Task.FromResult(false);

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(m =>
                m.PerfumeriaId == perfumeriaId &&
                m.UsuarioId == usuarioId &&
                m.Estado == EstadoMembresia.Activa &&
                m.Perfumeria.Activa &&
                (m.Rol == RolPerfumeria.Propietario ||
                 m.Rol == RolPerfumeria.Administrador),
                cancellationToken);
    }

    public Task<bool> UsuarioPuedeGestionarMembresiaAsync(
        Guid perfumeriaId,
        Guid usuarioSolicitanteId,
        Guid usuarioObjetivoId,
        RolPerfumeria? nuevoRol = null,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            usuarioSolicitanteId == Guid.Empty ||
            usuarioObjetivoId == Guid.Empty ||
            usuarioSolicitanteId == usuarioObjetivoId)
        {
            return Task.FromResult(false);
        }

        if (nuevoRol.HasValue &&
            (!Enum.IsDefined(nuevoRol.Value) ||
             nuevoRol.Value == RolPerfumeria.Propietario))
        {
            return Task.FromResult(false);
        }

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(solicitante =>
                solicitante.PerfumeriaId == perfumeriaId &&
                solicitante.UsuarioId == usuarioSolicitanteId &&
                solicitante.Estado == EstadoMembresia.Activa &&
                solicitante.Perfumeria.Activa &&
                (
                    solicitante.Rol == RolPerfumeria.Propietario ||
                    (
                        solicitante.Rol == RolPerfumeria.Administrador &&
                        (!nuevoRol.HasValue ||
                         nuevoRol.Value != RolPerfumeria.Administrador) &&
                        _context.PerfumeriasUsuarios.Any(objetivo =>
                            objetivo.PerfumeriaId == perfumeriaId &&
                            objetivo.UsuarioId == usuarioObjetivoId &&
                            !objetivo.EsPropietario &&
                            objetivo.Rol != RolPerfumeria.Administrador &&
                            objetivo.Estado != EstadoMembresia.Retirada)
                    )
                ) &&
                _context.PerfumeriasUsuarios.Any(objetivo =>
                    objetivo.PerfumeriaId == perfumeriaId &&
                    objetivo.UsuarioId == usuarioObjetivoId &&
                    !objetivo.EsPropietario &&
                    objetivo.Estado != EstadoMembresia.Retirada),
                cancellationToken);
    }

    public Task<PerfumeriaUsuario?> ObtenerMembresiaAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || usuarioId == Guid.Empty)
            return Task.FromResult<PerfumeriaUsuario?>(null);

        // Se obtiene la entidad rastreada para modificarla
        // dentro de la transacción correspondiente.
        return _context.PerfumeriasUsuarios
            .FirstOrDefaultAsync(
                m => m.PerfumeriaId == perfumeriaId &&
                     m.UsuarioId == usuarioId,
                cancellationToken);
    }

    public void Agregar(Perfumeria perfumeria)
    {
        ArgumentNullException.ThrowIfNull(perfumeria);

        _context.Perfumerias.Add(perfumeria);
    }
}
