
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Commands.CrearProducto;

public sealed class CrearProductoHandler
{
    private readonly IProductoRepository _productos;
    private readonly IUnitOfWork _unitOfWork;

    public CrearProductoHandler(
        IProductoRepository productos,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(
        CrearProductoCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 1. Validar identificadores.
        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.");

        if (command.UsuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException(
                "El identificador del usuario es obligatorio.");

        // 2. Validar datos obligatorios.
        if (string.IsNullOrWhiteSpace(command.Marca))
            throw new ArgumentException("La marca es obligatoria.");

        if (string.IsNullOrWhiteSpace(command.Nombre))
            throw new ArgumentException("El nombre del perfume es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Concentracion))
            throw new ArgumentException("La concentración es obligatoria.");

        var marca = command.Marca.Trim();
        var nombre = command.Nombre.Trim();
        var concentracion = command.Concentracion.Trim();

        if (marca.Length > 120)
            throw new ArgumentException(
                "La marca no puede superar los 120 caracteres.");

        if (nombre.Length > 180)
            throw new ArgumentException(
                "El nombre no puede superar los 180 caracteres.");

        if (concentracion.Length > 60)
            throw new ArgumentException(
                "La concentración no puede superar los 60 caracteres.");

        if (command.Descripcion?.Length > 1500)
            throw new ArgumentException(
                "La descripción no puede superar los 1500 caracteres.");

        if (command.FamiliaOlfativa?.Length > 100)
            throw new ArgumentException(
                "La familia olfativa no puede superar los 100 caracteres.");

        if (!Enum.IsDefined(command.Tipo))
            throw new ArgumentException(
                "El tipo de perfume no es válido.");

        // 3. Validar notas olfativas.
        if (command.NotasOlfativas is null)
            throw new ArgumentException(
                "La lista de notas olfativas es obligatoria.");

        foreach (var nota in command.NotasOlfativas)
        {
            if (nota is null)
                throw new ArgumentException(
                    "La lista contiene una nota olfativa inválida.");

            if (string.IsNullOrWhiteSpace(nota.Nombre))
                throw new ArgumentException(
                    "El nombre de cada nota olfativa es obligatorio.");

            if (!Enum.IsDefined(nota.Etapa))
                throw new ArgumentException(
                    "Una de las etapas olfativas no es válida.");
        }

        // 4. Validar presentaciones.
        if (command.Presentaciones is null ||
            command.Presentaciones.Count == 0)
        {
            throw new ArgumentException(
                "El producto debe tener al menos una presentación.");
        }

        foreach (var presentacion in command.Presentaciones)
        {
            if (presentacion is null)
                throw new ArgumentException(
                    "La lista contiene una presentación inválida.");

            if (!Enum.IsDefined(presentacion.Tipo))
                throw new ArgumentException(
                    "El tipo de presentación no es válido.");

            if (presentacion.VolumenMl <= 0)
                throw new ArgumentException(
                    "El volumen de cada presentación debe ser mayor que cero.");

            if (presentacion.PrecioVenta < 0)
                throw new ArgumentException(
                    "El precio de venta no puede ser negativo.");
        }

        // 5. Comprobar permisos del usuario.
        var puedeGestionar =
            await _productos.UsuarioPuedeGestionarCatalogoAsync(
                command.PerfumeriaId,
                command.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedeGestionar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para registrar productos en esta perfumería.");
        }

        var productoId = Guid.Empty;

        // 6. Ejecutar el registro dentro de una transacción.
        await _unitOfWork.EjecutarEnTransaccionAsync(async ct =>
        {
            // Evitar productos duplicados dentro de la misma perfumería.
            var nombreExiste = await _productos.ExisteNombreAsync(
                command.PerfumeriaId,
                marca,
                nombre,
                cancellationToken: ct);

            if (nombreExiste)
            {
                throw new InvalidOperationException(
                    "Ya existe un producto con esa marca y nombre en esta perfumería.");
            }

            // Crear el producto principal.
            var producto = new Producto(
                command.PerfumeriaId,
                marca,
                nombre,
                command.Tipo,
                concentracion,
                command.Descripcion,
                command.FamiliaOlfativa);

            // Agregar notas olfativas.
            foreach (var nota in command.NotasOlfativas)
            {
                producto.AgregarNotaOlfativa(
                    nota.Nombre,
                    nota.Etapa);
            }

            // Agregar presentaciones comerciales.
            foreach (var presentacion in command.Presentaciones)
            {
                producto.AgregarPresentacion(
                    presentacion.Tipo,
                    presentacion.VolumenMl,
                    presentacion.PrecioVenta);
            }

            // Registrar el agregado completo.
            _productos.Agregar(producto);

            productoId = producto.Id;

        }, cancellationToken);

        return productoId;
    }
}
