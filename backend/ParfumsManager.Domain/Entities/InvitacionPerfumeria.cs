
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

/// <summary>
/// Invitación de una persona para formar parte de una perfumería.
/// Es independiente de la membresía y permite invitar usuarios
/// que todavía no tienen una cuenta registrada.
/// </summary>
public class InvitacionPerfumeria
{
    private InvitacionPerfumeria()
    {
        // Constructor requerido por Entity Framework Core.
    }

    public InvitacionPerfumeria(
        Guid perfumeriaId,
        string correo,
        RolPerfumeria rol,
        string tokenHash,
        Guid usuarioInvitadorId,
        DateTimeOffset fechaExpiracion)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.",
                nameof(perfumeriaId));

        if (string.IsNullOrWhiteSpace(correo))
            throw new ArgumentException(
                "El correo es obligatorio.",
                nameof(correo));

        if (!Enum.IsDefined(rol) || rol == RolPerfumeria.Propietario)
            throw new ArgumentException(
                "El rol de la invitación no es válido.",
                nameof(rol));

        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException(
                "El hash del token es obligatorio.",
                nameof(tokenHash));

        if (usuarioInvitadorId == Guid.Empty)
            throw new ArgumentException(
                "El usuario que invita es obligatorio.",
                nameof(usuarioInvitadorId));

        if (fechaExpiracion <= DateTimeOffset.UtcNow)
            throw new ArgumentException(
                "La fecha de expiración debe ser futura.",
                nameof(fechaExpiracion));

        Id = Guid.NewGuid();
        PerfumeriaId = perfumeriaId;
        Correo = correo.Trim();
        CorreoNormalizado = correo.Trim().ToUpperInvariant();
        Rol = rol;
        TokenHash = tokenHash;
        UsuarioInvitadorId = usuarioInvitadorId;
        FechaCreacion = DateTimeOffset.UtcNow;
        FechaExpiracion = fechaExpiracion;
        Estado = EstadoInvitacion.Pendiente;
    }

    public Guid Id { get; private set; }

    public Guid PerfumeriaId { get; private set; }

    public string Correo { get; private set; } = string.Empty;

    public string CorreoNormalizado { get; private set; } = string.Empty;

    public RolPerfumeria Rol { get; private set; }

    public string TokenHash { get; private set; } = string.Empty;

    public Guid UsuarioInvitadorId { get; private set; }

    public Guid? UsuarioAceptanteId { get; private set; }

    public EstadoInvitacion Estado { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset FechaExpiracion { get; private set; }

    public DateTimeOffset? FechaRespuesta { get; private set; }

    public void Aceptar(Guid usuarioId, string correoUsuario)
    {
        ValidarUsuarioDestinatario(usuarioId, correoUsuario);
        ValidarPendiente();

        UsuarioAceptanteId = usuarioId;
        Estado = EstadoInvitacion.Aceptada;
        FechaRespuesta = DateTimeOffset.UtcNow;
    }

    public void Rechazar(Guid usuarioId, string correoUsuario)
    {
        ValidarUsuarioDestinatario(usuarioId, correoUsuario);
        ValidarPendiente();

        Estado = EstadoInvitacion.Rechazada;
        FechaRespuesta = DateTimeOffset.UtcNow;
    }

    public void Cancelar()
    {
        ValidarPendiente();

        Estado = EstadoInvitacion.Cancelada;
        FechaRespuesta = DateTimeOffset.UtcNow;
    }

    public void Expirar()
    {
        if (Estado != EstadoInvitacion.Pendiente)
            throw new InvalidOperationException(
                "Solo se pueden expirar invitaciones pendientes.");

        if (DateTimeOffset.UtcNow < FechaExpiracion)
            throw new InvalidOperationException(
                "La invitación todavía no ha vencido.");

        Estado = EstadoInvitacion.Expirada;
        FechaRespuesta = DateTimeOffset.UtcNow;
    }

    private void ValidarUsuarioDestinatario(
        Guid usuarioId,
        string correoUsuario)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario es obligatorio.",
                nameof(usuarioId));

        if (string.IsNullOrWhiteSpace(correoUsuario))
            throw new ArgumentException(
                "El correo del usuario es obligatorio.",
                nameof(correoUsuario));

        var correoNormalizado = correoUsuario.Trim().ToUpperInvariant();

        if (CorreoNormalizado != correoNormalizado)
            throw new UnauthorizedAccessException(
                "Esta invitación no pertenece al correo de la cuenta.");
    }

    private void ValidarPendiente()
    {
        if (Estado != EstadoInvitacion.Pendiente)
            throw new InvalidOperationException(
                "La invitación ya no está pendiente.");

        if (DateTimeOffset.UtcNow >= FechaExpiracion)
            throw new InvalidOperationException(
                "La invitación ha expirado.");
    }
}
