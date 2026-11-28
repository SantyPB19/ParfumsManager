namespace ParfumsManager.Api.Contracts.Inventario;

public sealed record RegistrarEntradaRequest(
    int Cantidad,
    string Motivo
);