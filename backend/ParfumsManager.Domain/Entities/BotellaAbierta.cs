
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class BotellaAbierta
{
    private BotellaAbierta()
    {
    }

    internal BotellaAbierta(
        Guid perfumeriaId,
        Guid productoId,
        Guid presentacionOrigenId,
        decimal volumenInicialMl,
        Guid usuarioId)
    {
        Validar(
            perfumeriaId,
            productoId,
            presentacionOrigenId,
            volumenInicialMl,
            usuarioId);

        Id = Guid.NewGuid();
        PerfumeriaId = perfumeriaId;
        ProductoId = productoId;
        PresentacionOrigenId = presentacionOrigenId;
        VolumenInicialMl = volumenInicialMl;
        VolumenDisponibleMl = volumenInicialMl;
        UsuarioAperturaId = usuarioId;
        FechaApertura = DateTimeOffset.UtcNow;
        Estado = EstadoBotellaAbierta.Disponible;
    }

    public static BotellaAbierta Crear(
        Guid perfumeriaId,
        Guid productoId,
        Guid presentacionOrigenId,
        decimal volumenInicialMl,
        Guid usuarioId)
    {
        return new BotellaAbierta(
            perfumeriaId,
            productoId,
            presentacionOrigenId,
            volumenInicialMl,
            usuarioId);
    }

    public Guid Id { get; private set; }

    public Guid PerfumeriaId { get; private set; }

    public Guid ProductoId { get; private set; }

    public Guid PresentacionOrigenId { get; private set; }

    public decimal VolumenInicialMl { get; private set; }

    public decimal VolumenDisponibleMl { get; private set; }

    public Guid UsuarioAperturaId { get; private set; }

    public DateTimeOffset FechaApertura { get; private set; }

    public DateTimeOffset? FechaAgotamiento { get; private set; }

    public EstadoBotellaAbierta Estado { get; private set; }

    public string? MotivoCierre { get; private set; }

    public DateTimeOffset? FechaCierre { get; private set; }

    public ProductoPresentacion PresentacionOrigen { get; private set; } = null!;

    public ICollection<PreparacionDecant> Preparaciones { get; private set; }
        = new List<PreparacionDecant>();

    public ICollection<AjusteBotellaAbierta> Ajustes { get; private set; }
        = new List<AjusteBotellaAbierta>();

    public void Consumir(
        decimal volumenMl,
        Guid usuarioId)
    {
        if (volumenMl <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(volumenMl),
                "El volumen consumido debe ser mayor que cero.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));

        if (Estado != EstadoBotellaAbierta.Disponible)
            throw new InvalidOperationException(
                "La botella no está disponible para preparar decants.");

        if (volumenMl > VolumenDisponibleMl)
            throw new InvalidOperationException(
                "La botella no tiene suficientes mililitros disponibles.");

        VolumenDisponibleMl -= volumenMl;

        if (VolumenDisponibleMl == 0)
        {
            Estado = EstadoBotellaAbierta.Agotada;
            FechaAgotamiento = DateTimeOffset.UtcNow;
        }
    }

    public AjusteBotellaAbierta AjustarVolumen(
        decimal volumenNuevoMl,
        string motivo,
        Guid usuarioId)
    {
        if (volumenNuevoMl < 0)
            throw new ArgumentOutOfRangeException(
                nameof(volumenNuevoMl),
                "El volumen no puede ser negativo.");

        ValidarMotivoYUsuario(motivo, usuarioId);

        if (Estado == EstadoBotellaAbierta.Cerrada)
            throw new InvalidOperationException(
                "No se puede ajustar una botella cerrada.");

        if (volumenNuevoMl > VolumenInicialMl)
            throw new InvalidOperationException(
                "El volumen ajustado no puede superar el volumen inicial de la botella.");

        var anterior = VolumenDisponibleMl;

        if (anterior == volumenNuevoMl)
            throw new InvalidOperationException(
                "El volumen nuevo debe ser diferente al volumen disponible actual.");

        var ajuste = new AjusteBotellaAbierta(
            Id,
            anterior,
            volumenNuevoMl,
            motivo,
            usuarioId);

        VolumenDisponibleMl = volumenNuevoMl;

        if (volumenNuevoMl == 0)
        {
            Estado = EstadoBotellaAbierta.Agotada;
            FechaAgotamiento = DateTimeOffset.UtcNow;
        }
        else
        {
            Estado = EstadoBotellaAbierta.Disponible;
            FechaAgotamiento = null;
        }

        Ajustes.Add(ajuste);

        return ajuste;
    }

    public void Cerrar(
        string motivo,
        Guid usuarioId)
    {
        ValidarMotivoYUsuario(motivo, usuarioId);

        if (Estado == EstadoBotellaAbierta.Cerrada)
            throw new InvalidOperationException(
                "La botella ya está cerrada.");

        Estado = EstadoBotellaAbierta.Cerrada;
        MotivoCierre = motivo.Trim();
        FechaCierre = DateTimeOffset.UtcNow;
    }

    private static void Validar(
        Guid perfumeriaId,
        Guid productoId,
        Guid presentacionOrigenId,
        decimal volumenInicialMl,
        Guid usuarioId)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.",
                nameof(perfumeriaId));

        if (productoId == Guid.Empty)
            throw new ArgumentException(
                "El producto es obligatorio.",
                nameof(productoId));

        if (presentacionOrigenId == Guid.Empty)
            throw new ArgumentException(
                "La presentación de origen es obligatoria.",
                nameof(presentacionOrigenId));

        if (volumenInicialMl <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(volumenInicialMl),
                "El volumen inicial debe ser mayor que cero.");

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));
    }

    private static void ValidarMotivoYUsuario(
        string motivo,
        Guid usuarioId)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException(
                "El motivo es obligatorio.",
                nameof(motivo));

        if (motivo.Trim().Length > 300)
            throw new ArgumentException(
                "El motivo no puede superar los 300 caracteres.",
                nameof(motivo));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario responsable es obligatorio.",
                nameof(usuarioId));
    }
}
