using Microsoft.AspNetCore.Identity;

namespace ParfumsManager.Infrastructure.Identity;

/// <summary>
/// Cuenta global. Los permisos dentro de cada negocio se determinan mediante PerfumeriaUsuario.
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser()
    {
        Id = Guid.NewGuid();
        FechaCreacion = DateTimeOffset.UtcNow;
        Activo = true;
    }

    public string NombreCompleto { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTimeOffset FechaCreacion { get; set; }
    public DateTimeOffset? FechaActualizacion { get; set; }

    public ICollection<ParfumsManager.Domain.Entities.PerfumeriaUsuario> Membresias { get; set; } =
        new List<ParfumsManager.Domain.Entities.PerfumeriaUsuario>();
}
