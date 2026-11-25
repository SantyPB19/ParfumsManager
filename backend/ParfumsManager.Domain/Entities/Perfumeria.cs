namespace ParfumsManager.Domain.Entities;

public class Perfumeria
{
    private Perfumeria()
    {
        // Constructor requerido por Entity Framework Core.
    }

    public Perfumeria(string nombreComercial, string slug)
    {
        Id = Guid.NewGuid();
        ValidarDatosBasicos(nombreComercial, slug);
        NombreComercial = nombreComercial.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        Activa = true;
        FechaCreacion = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public string NombreComercial { get; private set; } = string.Empty;

    public string Slug { get; private set; } = string.Empty;

    public string? NombreLegal { get; private set; }

    public string? Nit { get; private set; }

    public string? TelefonoContacto { get; private set; }

    public string? CorreoContacto { get; private set; }

    public bool Activa { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset? FechaActualizacion { get; private set; }

    public ICollection<PerfumeriaUsuario> Usuarios { get; private set; }
        = new List<PerfumeriaUsuario>();

    public ICollection<Producto> Productos { get; private set; }
        = new List<Producto>();

    public void CambiarDatosBasicos(string nombreComercial, string slug)
    {
        ValidarDatosBasicos(nombreComercial, slug);

        NombreComercial = nombreComercial.Trim();
        Slug = slug.Trim().ToLowerInvariant();

        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void ActualizarContacto(
        string? nombreLegal,
        string? nit,
        string? telefono,
        string? correo)
    {
        NombreLegal = NormalizarOpcional(nombreLegal);
        Nit = NormalizarOpcional(nit);
        TelefonoContacto = NormalizarOpcional(telefono);
        CorreoContacto = NormalizarOpcional(correo)?.ToLowerInvariant();

        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void CambiarEstado(bool activa)
    {
        Activa = activa;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    private static void ValidarDatosBasicos(
        string nombreComercial,
        string slug)
    {
        if (string.IsNullOrWhiteSpace(nombreComercial))
            throw new ArgumentException(
                "El nombre comercial es obligatorio.",
                nameof(nombreComercial));

        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException(
                "El identificador público (slug) es obligatorio.",
                nameof(slug));
    }

    private static string? NormalizarOpcional(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}