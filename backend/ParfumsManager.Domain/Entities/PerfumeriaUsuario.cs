
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

/// <summary>
/// Membresía de un usuario dentro de una perfumería.
/// El rol y la condición de propietario son datos distintos.
/// </summary>
public class PerfumeriaUsuario
{
    private PerfumeriaUsuario()
    {
        // Constructor requerido por Entity Framework Core.
    }

    public PerfumeriaUsuario(
        Guid perfumeriaId,
        Guid usuarioId,
        RolPerfumeria rol,
        bool esPropietario = false)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.",
                nameof(perfumeriaId));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException(
                "El usuario es obligatorio.",
                nameof(usuarioId));

        if (!Enum.IsDefined(rol))
            throw new ArgumentOutOfRangeException(
                nameof(rol),
                "El rol de la membresía no es válido.");

        if (esPropietario && rol != RolPerfumeria.Propietario)
            throw new ArgumentException(
                "La membresía propietaria debe tener el rol Propietario.",
                nameof(rol));

        if (!esPropietario && rol == RolPerfumeria.Propietario)
            throw new ArgumentException(
                "El rol Propietario solo puede asignarse mediante la creación o transferencia de propiedad.",
                nameof(rol));

        PerfumeriaId = perfumeriaId;
        UsuarioId = usuarioId;
        Rol = rol;
        EsPropietario = esPropietario;
        Estado = esPropietario
            ? EstadoMembresia.Activa
            : EstadoMembresia.InvitacionPendiente;

        FechaIngreso = DateTimeOffset.UtcNow;
        FechaActivacion = esPropietario ? FechaIngreso : null;
    }

    public Guid PerfumeriaId { get; private set; }

    public Guid UsuarioId { get; private set; }

    public RolPerfumeria Rol { get; private set; }

    public bool EsPropietario { get; private set; }

    public EstadoMembresia Estado { get; private set; }

    public DateTimeOffset FechaIngreso { get; private set; }

    public DateTimeOffset? FechaActivacion { get; private set; }

    public Perfumeria Perfumeria { get; private set; } = null!;

    public void Activar()
    {
        if (Estado is EstadoMembresia.Retirada or EstadoMembresia.Suspendida)
        {
            throw new InvalidOperationException(
                "No se puede activar una membresía retirada o suspendida desde esta operación.");
        }

        Estado = EstadoMembresia.Activa;
        FechaActivacion ??= DateTimeOffset.UtcNow;
    }

    public void Reactivar()
    {
        if (EsPropietario)
            throw new InvalidOperationException(
                "El propietario no puede reactivarse mediante esta operación.");

        if (Estado != EstadoMembresia.Suspendida)
            throw new InvalidOperationException(
                "Solo se pueden reactivar membresías suspendidas.");

        Estado = EstadoMembresia.Activa;
        FechaActivacion ??= DateTimeOffset.UtcNow;
    }

    public void CambiarRol(RolPerfumeria nuevoRol)
    {
        if (!Enum.IsDefined(nuevoRol))
            throw new ArgumentOutOfRangeException(
                nameof(nuevoRol),
                "El nuevo rol no es válido.");

        if (EsPropietario && nuevoRol != RolPerfumeria.Propietario)
            throw new InvalidOperationException(
                "La propiedad debe transferirse antes de cambiar el rol del propietario.");

        if (!EsPropietario && nuevoRol == RolPerfumeria.Propietario)
            throw new InvalidOperationException(
                "La asignación de propiedad debe realizarse mediante el proceso de transferencia.");

        Rol = nuevoRol;
    }

    public void Suspender()
    {
        if (EsPropietario)
            throw new InvalidOperationException(
                "La propiedad debe transferirse antes de suspender al propietario.");

        if (Estado != EstadoMembresia.Activa)
            throw new InvalidOperationException(
                "Solo se pueden suspender membresías activas.");

        Estado = EstadoMembresia.Suspendida;
    }

    public void Retirar()
    {
        if (EsPropietario)
            throw new InvalidOperationException(
                "La propiedad debe transferirse antes de retirar al propietario.");

        if (Estado == EstadoMembresia.Retirada)
            throw new InvalidOperationException(
                "La membresía ya fue retirada.");

        Estado = EstadoMembresia.Retirada;
    }

    /// <summary>
    /// Se utiliza dentro de la transacción de transferencia de propiedad.
    /// </summary>
    public void AsignarPropiedad()
    {
        if (Estado != EstadoMembresia.Activa)
            throw new InvalidOperationException(
                "Solo un miembro activo puede ser propietario.");

        EsPropietario = true;
        Rol = RolPerfumeria.Propietario;
    }

    /// <summary>
    /// Se utiliza dentro de la transacción de transferencia de propiedad.
    /// </summary>
    public void CederPropiedad(RolPerfumeria rolPosterior)
    {
        if (!Enum.IsDefined(rolPosterior))
            throw new ArgumentOutOfRangeException(
                nameof(rolPosterior),
                "El rol posterior no es válido.");

        if (!EsPropietario)
            throw new InvalidOperationException(
                "La membresía no es propietaria.");

        if (rolPosterior == RolPerfumeria.Propietario)
            throw new ArgumentException(
                "El rol posterior no puede seguir siendo Propietario.",
                nameof(rolPosterior));

        EsPropietario = false;
        Rol = rolPosterior;
    }
}
