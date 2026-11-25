using Microsoft.EntityFrameworkCore;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Infrastructure.Data;

namespace ParfumsManager.Infrastructure.Persistence.Repositories;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExisteActivoAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        return _context.Users.AnyAsync(
            usuario => usuario.Id == usuarioId && usuario.Activo,
            cancellationToken);
    }
}