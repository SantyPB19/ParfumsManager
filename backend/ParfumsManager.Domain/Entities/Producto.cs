
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Domain.Entities;

public class Producto
{
    private Producto()
    {
        // Constructor requerido por Entity Framework Core.
    }

    public Producto(
        Guid perfumeriaId,
        string marca,
        string nombre,
        TipoPerfume tipo,
        string concentracion,
        string? descripcion = null,
        string? familiaOlfativa = null)
    {
        ValidarDatos(
            perfumeriaId,
            marca,
            nombre,
            tipo,
            concentracion);

        Id = Guid.NewGuid();
        PerfumeriaId = perfumeriaId;
        Marca = marca.Trim();
        Nombre = nombre.Trim();
        Tipo = tipo;
        Concentracion = concentracion.Trim();
        Descripcion = NormalizarOpcional(descripcion);
        FamiliaOlfativa = NormalizarOpcional(familiaOlfativa);
        Activo = true;
        FechaCreacion = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid PerfumeriaId { get; private set; }

    public string Marca { get; private set; } = string.Empty;

    public string Nombre { get; private set; } = string.Empty;

    public TipoPerfume Tipo { get; private set; }

    public string Concentracion { get; private set; } = string.Empty;

    public string? Descripcion { get; private set; }

    public string? FamiliaOlfativa { get; private set; }

    public bool Activo { get; private set; }

    public DateTimeOffset FechaCreacion { get; private set; }

    public DateTimeOffset? FechaActualizacion { get; private set; }

    public Perfumeria Perfumeria { get; private set; } = null!;

    public ICollection<ProductoNotaOlfativa> NotasOlfativas { get; private set; }
        = new List<ProductoNotaOlfativa>();

    public ICollection<ProductoPresentacion> Presentaciones { get; private set; }
        = new List<ProductoPresentacion>();

    public void ActualizarDatos(
        string marca,
        string nombre,
        TipoPerfume tipo,
        string concentracion,
        string? descripcion,
        string? familiaOlfativa)
    {
        ValidarDatos(
            PerfumeriaId,
            marca,
            nombre,
            tipo,
            concentracion);

        Marca = marca.Trim();
        Nombre = nombre.Trim();
        Tipo = tipo;
        Concentracion = concentracion.Trim();
        Descripcion = NormalizarOpcional(descripcion);
        FamiliaOlfativa = NormalizarOpcional(familiaOlfativa);
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void ActualizarNotasOlfativas(
        IReadOnlyCollection<NotaOlfativaActualizacion> notas)
    {
        ArgumentNullException.ThrowIfNull(notas);

        var notasValidas = notas.ToList();

        foreach (var nota in notasValidas)
        {
            if (string.IsNullOrWhiteSpace(nota.Nombre))
                throw new ArgumentException(
                    "El nombre de la nota es obligatorio.");

            if (nota.Nombre.Trim().Length > 100)
                throw new ArgumentException(
                    "El nombre de la nota no puede superar los 100 caracteres.");

            if (!Enum.IsDefined(nota.Etapa))
                throw new ArgumentException(
                    "La etapa de la nota olfativa no es válida.");
        }

        var duplicadas = notasValidas
            .GroupBy(
                x => $"{(int)x.Etapa}|{x.Nombre.Trim()}",
                StringComparer.OrdinalIgnoreCase)
            .Any(x => x.Count() > 1);

        if (duplicadas)
            throw new InvalidOperationException(
                "No pueden existir notas duplicadas en la misma etapa.");

        var idsExistentes = NotasOlfativas
            .Select(x => x.Id)
            .ToHashSet();

        var idsRecibidos = notasValidas
            .Where(x => x.Id.HasValue)
            .Select(x => x.Id!.Value)
            .ToList();

        if (idsRecibidos.Count != idsRecibidos.Distinct().Count())
            throw new InvalidOperationException(
                "Una nota olfativa no puede enviarse más de una vez.");

        if (idsRecibidos.Any(x => !idsExistentes.Contains(x)))
            throw new InvalidOperationException(
                "Una nota olfativa no pertenece a este producto.");

        // Se eliminan las notas que no fueron incluidas en la actualización.
        var notasAEliminar = NotasOlfativas
            .Where(x => !idsRecibidos.Contains(x.Id))
            .ToList();

        foreach (var nota in notasAEliminar)
            NotasOlfativas.Remove(nota);

        // Se actualizan las notas que ya existen.
        foreach (var notaDto in notasValidas.Where(x => x.Id.HasValue))
        {
            var notaExistente = NotasOlfativas.First(
                x => x.Id == notaDto.Id!.Value);

            notaExistente.Actualizar(
                notaDto.Nombre.Trim(),
                notaDto.Etapa);
        }

        // Se crean las notas nuevas.
        foreach (var notaDto in notasValidas.Where(x => !x.Id.HasValue))
        {
            NotasOlfativas.Add(
                new ProductoNotaOlfativa(
                    Id,
                    notaDto.Nombre.Trim(),
                    notaDto.Etapa));
        }

        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public void ActualizarPresentaciones(
        IReadOnlyCollection<PresentacionActualizacion> presentaciones)
    {
        ArgumentNullException.ThrowIfNull(presentaciones);

        var presentacionesValidas = presentaciones.ToList();

        foreach (var presentacion in presentacionesValidas)
        {
            if (!Enum.IsDefined(presentacion.Tipo))
                throw new ArgumentException(
                    "El tipo de presentación no es válido.");

            if (presentacion.VolumenMl <= 0)
                throw new ArgumentException(
                    "El volumen debe ser mayor que cero.");

            if (presentacion.PrecioVenta < 0)
                throw new ArgumentException(
                    "El precio de venta no puede ser negativo.");
        }

        var duplicadas = presentacionesValidas
            .GroupBy(
                x => $"{(int)x.Tipo}|{x.VolumenMl}",
                StringComparer.OrdinalIgnoreCase)
            .Any(x => x.Count() > 1);

        if (duplicadas)
            throw new InvalidOperationException(
                "No pueden existir presentaciones duplicadas.");

        var idsExistentes = Presentaciones
            .Select(x => x.Id)
            .ToHashSet();

        var idsRecibidos = presentacionesValidas
            .Where(x => x.Id.HasValue)
            .Select(x => x.Id!.Value)
            .ToList();

        if (idsRecibidos.Count != idsRecibidos.Distinct().Count())
            throw new InvalidOperationException(
                "Una presentación no puede enviarse más de una vez.");

        if (idsRecibidos.Any(x => !idsExistentes.Contains(x)))
            throw new InvalidOperationException(
                "Una presentación no pertenece a este producto.");

        // Las presentaciones omitidas se desactivan.
        foreach (var presentacionExistente in Presentaciones)
        {
            if (!idsRecibidos.Contains(presentacionExistente.Id))
                presentacionExistente.CambiarEstado(false);
        }

        // Se actualizan las presentaciones existentes.
        foreach (var presentacionDto in presentacionesValidas
                     .Where(x => x.Id.HasValue))
        {
            var presentacionExistente = Presentaciones.First(
                x => x.Id == presentacionDto.Id!.Value);

            presentacionExistente.ActualizarPrecio(
                presentacionDto.PrecioVenta);

            presentacionExistente.CambiarEstado(
                presentacionDto.Activa);
        }

        // Se crean las presentaciones nuevas.
        foreach (var presentacionDto in presentacionesValidas
                     .Where(x => !x.Id.HasValue))
        {
            var nuevaPresentacion = new ProductoPresentacion(
                Id,
                presentacionDto.Tipo,
                presentacionDto.VolumenMl,
                presentacionDto.PrecioVenta);

            nuevaPresentacion.CambiarEstado(
                presentacionDto.Activa);

            Presentaciones.Add(nuevaPresentacion);
        }

        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public ProductoNotaOlfativa AgregarNotaOlfativa(
        string nombre,
        EtapaNotaOlfativa etapa)
    {
        var notaNormalizada = NormalizarObligatorio(
            nombre,
            nameof(nombre));

        if (!Enum.IsDefined(etapa))
            throw new ArgumentException(
                "La etapa de la nota olfativa no es válida.",
                nameof(etapa));

        bool yaExiste = NotasOlfativas.Any(x =>
            x.Etapa == etapa &&
            string.Equals(
                x.Nombre,
                notaNormalizada,
                StringComparison.OrdinalIgnoreCase));

        if (yaExiste)
            throw new InvalidOperationException(
                "Esta nota olfativa ya existe en la misma etapa.");

        var nota = new ProductoNotaOlfativa(
            Id,
            notaNormalizada,
            etapa);

        NotasOlfativas.Add(nota);

        FechaActualizacion = DateTimeOffset.UtcNow;

        return nota;
    }

    public void EliminarNotaOlfativa(Guid notaId)
    {
        var nota = NotasOlfativas.FirstOrDefault(x => x.Id == notaId);

        if (nota is null)
            throw new InvalidOperationException(
                "La nota olfativa no existe en este producto.");

        NotasOlfativas.Remove(nota);

        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    public ProductoPresentacion AgregarPresentacion(
        TipoPresentacion tipo,
        decimal volumenMl,
        decimal precioVenta)
    {
        bool yaExiste = Presentaciones.Any(x =>
            x.Tipo == tipo &&
            x.VolumenMl == volumenMl &&
            x.Activa);

        if (yaExiste)
            throw new InvalidOperationException(
                "Ya existe una presentación activa con ese tipo y volumen.");

        var presentacion = new ProductoPresentacion(
            Id,
            tipo,
            volumenMl,
            precioVenta);

        Presentaciones.Add(presentacion);

        FechaActualizacion = DateTimeOffset.UtcNow;

        return presentacion;
    }

    public void CambiarEstado(bool activo)
    {
        Activo = activo;
        FechaActualizacion = DateTimeOffset.UtcNow;
    }

    private static void ValidarDatos(
        Guid perfumeriaId,
        string marca,
        string nombre,
        TipoPerfume tipo,
        string concentracion)
    {
        if (perfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "La perfumería es obligatoria.",
                nameof(perfumeriaId));

        NormalizarObligatorio(marca, nameof(marca));
        NormalizarObligatorio(nombre, nameof(nombre));
        NormalizarObligatorio(concentracion, nameof(concentracion));

        if (!Enum.IsDefined(tipo))
            throw new ArgumentException(
                "El tipo de perfume no es válido.",
                nameof(tipo));
    }

    private static string NormalizarObligatorio(
        string valor,
        string nombreParametro)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException(
                "Este campo es obligatorio.",
                nombreParametro);

        return valor.Trim();
    }

    private static string? NormalizarOpcional(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}

public sealed record NotaOlfativaActualizacion(
    Guid? Id,
    string Nombre,
    EtapaNotaOlfativa Etapa);

public sealed record PresentacionActualizacion(
    Guid? Id,
    TipoPresentacion Tipo,
    decimal VolumenMl,
    decimal PrecioVenta,
    bool Activa);
