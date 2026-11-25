using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Abstractions.Persistence.Productos;

public sealed record ProductoNotaOlfativaDto(
    Guid Id,
    string Nombre,
    EtapaNotaOlfativa Etapa
);