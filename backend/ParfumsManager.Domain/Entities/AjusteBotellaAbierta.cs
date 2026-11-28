namespace ParfumsManager.Domain.Entities;

public class AjusteBotellaAbierta
{
    private AjusteBotellaAbierta()
    {
    }

    internal AjusteBotellaAbierta(
        Guid botellaAbiertaId,
        decimal volumenAnteriorMl,
        decimal volumenResultanteMl,
        string motivo,
        Guid usuarioId)
    {
        if (botellaAbiertaId == Guid.Empty)
            throw new ArgumentException(
                "La botella abierta es obligatoria.",
                nameof(botellaAbiertaId));

        if (volumenAnteriorMl < 0 || volumenResultanteMl < 0)
            throw new ArgumentOutOfRangeException(
                nameof(volumenResultanteMl));

        if (volumenAnteriorMl == volumenResultanteMl)
            throw new ArgumentException(
                "El volumen ajustado debe ser diferente al anterior.");

        if (string.IsNullOrWhiteSpace(motivo) ||
            motivo.Trim().Length > 300)
            throw new ArgumentException(
                "El motivo es obligatorio y no puede superar los 300 caracteres.",
                nameof(motivo));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));

        Id = Guid.NewGuid();
        BotellaAbiertaId = botellaAbiertaId;
        VolumenAnteriorMl = volumenAnteriorMl;
        VolumenResultanteMl = volumenResultanteMl;
        DiferenciaMl = volumenResultanteMl - volumenAnteriorMl;
        Motivo = motivo.Trim();
        UsuarioId = usuarioId;
        Fecha = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid BotellaAbiertaId { get; private set; }

    public decimal VolumenAnteriorMl { get; private set; }

    public decimal VolumenResultanteMl { get; private set; }

    public decimal DiferenciaMl { get; private set; }

    public string Motivo { get; private set; } = string.Empty;

    public Guid UsuarioId { get; private set; }

    public DateTimeOffset Fecha { get; private set; }

    public BotellaAbierta BotellaAbierta { get; private set; } = null!;
}