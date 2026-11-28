namespace ParfumsManager.Domain.Enums;

public enum EstadoPedido
{
    PendienteConfirmacion = 1,
    Confirmado = 2,
    EnPreparacion = 3,
    ListoParaRecoger = 4,
    Recogido = 5,
    EnCamino = 6,
    Entregado = 7,
    Cancelado = 8
}