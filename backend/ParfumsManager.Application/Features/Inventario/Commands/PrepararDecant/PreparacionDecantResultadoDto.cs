namespace ParfumsManager.Application.Features.Inventario.Commands.PrepararDecant;

public sealed record PreparacionDecantResultadoDto(
    Guid PreparacionId,
    Guid BotellaAbiertaId,
    Guid PresentacionDecantId,
    Guid ProductoId,
    string Marca,
    string NombreProducto,
    int UnidadesPreparadas,
    decimal VolumenPorUnidadMl,
    decimal VolumenTotalConsumidoMl,
    decimal VolumenRestanteBotellaMl,
    int UnidadesDisponiblesDecant,
    DateTimeOffset Fecha);
    