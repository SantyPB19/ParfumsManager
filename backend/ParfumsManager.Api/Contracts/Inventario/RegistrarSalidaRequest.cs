namespace ParfumsManager.Api.Contracts.Inventario;

public sealed record RegistrarSalidaRequest(
    int Cantidad,
    string Motivo
);