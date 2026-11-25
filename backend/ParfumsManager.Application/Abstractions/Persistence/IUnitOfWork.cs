namespace ParfumsManager.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    Task EjecutarEnTransaccionAsync(
        Func<CancellationToken, Task> operacion,
        CancellationToken cancellationToken = default);
}