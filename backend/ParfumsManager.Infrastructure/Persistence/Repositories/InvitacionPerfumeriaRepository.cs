
using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Data;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public sealed class InvitacionPerfumeriaRepository
    : IInvitacionPerfumeriaRepository
{
    private readonly AppDbContext _context;

    public InvitacionPerfumeriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> UsuarioPuedeInvitarAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        RolPerfumeria rolSolicitado,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            usuarioId == Guid.Empty ||
            !Enum.IsDefined(rolSolicitado) ||
            rolSolicitado == RolPerfumeria.Propietario)
        {
            return Task.FromResult(false);
        }

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(m =>
                m.PerfumeriaId == perfumeriaId &&
                m.UsuarioId == usuarioId &&
                m.Estado == EstadoMembresia.Activa &&
                m.Perfumeria.Activa &&
                (
                    m.Rol == RolPerfumeria.Propietario ||
                    (
                        m.Rol == RolPerfumeria.Administrador &&
                        rolSolicitado != RolPerfumeria.Administrador
                    )
                ),
                cancellationToken);
    }

    public Task<bool> UsuarioPuedeCancelarInvitacionAsync(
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
                (
                    m.Rol == RolPerfumeria.Propietario ||
                    m.Rol == RolPerfumeria.Administrador
                ),
                cancellationToken);
    }

    public async Task<bool> ExisteMembresiaPorCorreoAsync(
        Guid perfumeriaId,
        string correoNormalizado,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            string.IsNullOrWhiteSpace(correoNormalizado))
        {
            return false;
        }

        var correo = correoNormalizado.Trim().ToUpperInvariant();

        return await (
            from membresia in _context.PerfumeriasUsuarios.AsNoTracking()
            join usuario in _context.Users.AsNoTracking()
                on membresia.UsuarioId equals usuario.Id
            where membresia.PerfumeriaId == perfumeriaId
                && membresia.Estado != EstadoMembresia.Retirada
                && usuario.NormalizedEmail == correo
            select membresia
        ).AnyAsync(cancellationToken);
    }

    public Task<bool> ExisteMembresiaAsync(
        Guid perfumeriaId,
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || usuarioId == Guid.Empty)
            return Task.FromResult(false);

        return _context.PerfumeriasUsuarios
            .AsNoTracking()
            .AnyAsync(
                m => m.PerfumeriaId == perfumeriaId &&
                     m.UsuarioId == usuarioId,
                cancellationToken);
    }

    public Task<bool> ExisteInvitacionPendienteAsync(
        Guid perfumeriaId,
        string correoNormalizado,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty ||
            string.IsNullOrWhiteSpace(correoNormalizado))
        {
            return Task.FromResult(false);
        }

        var correo = correoNormalizado.Trim().ToUpperInvariant();

        return _context.InvitacionesPerfumeria
            .AsNoTracking()
            .AnyAsync(i =>
                i.PerfumeriaId == perfumeriaId &&
                i.CorreoNormalizado == correo &&
                i.Estado == EstadoInvitacion.Pendiente,
                cancellationToken);
    }

    public async Task<string?> ObtenerCorreoUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        if (usuarioId == Guid.Empty)
            return null;

        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Id == usuarioId && u.Activo)
            .Select(u => u.Email)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<InvitacionPerfumeria?> ObtenerPorTokenHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            return Task.FromResult<InvitacionPerfumeria?>(null);

        return _context.InvitacionesPerfumeria
            .FirstOrDefaultAsync(
                i => i.TokenHash == tokenHash,
                cancellationToken);
    }

    public Task<InvitacionPerfumeria?> ObtenerPorIdAsync(
        Guid perfumeriaId,
        Guid invitacionId,
        CancellationToken cancellationToken = default)
    {
        if (perfumeriaId == Guid.Empty || invitacionId == Guid.Empty)
            return Task.FromResult<InvitacionPerfumeria?>(null);

        return _context.InvitacionesPerfumeria
            .FirstOrDefaultAsync(
                i => i.Id == invitacionId &&
                     i.PerfumeriaId == perfumeriaId,
                cancellationToken);
    }

    public Task<bool> UsuarioTieneMembresiaActivaAsync(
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
                m.Estado == EstadoMembresia.Activa,
                cancellationToken);
    }

    public void Agregar(InvitacionPerfumeria invitacion)
    {
        ArgumentNullException.ThrowIfNull(invitacion);

        _context.InvitacionesPerfumeria.Add(invitacion);
    }

    public void AgregarMembresia(PerfumeriaUsuario membresia)
    {
        ArgumentNullException.ThrowIfNull(membresia);

        _context.PerfumeriasUsuarios.Add(membresia);
    }
}
