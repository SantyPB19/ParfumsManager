namespace ParfumsManager.Api.Contracts.Inventario;

public sealed record AjustarExistenciasRequest(
    int UnidadesNuevas,
    string Motivo
);