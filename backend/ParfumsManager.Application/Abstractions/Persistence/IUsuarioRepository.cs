
namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IUsuarioRepository
{
    Task<bool> ExisteActivoAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default);
}
