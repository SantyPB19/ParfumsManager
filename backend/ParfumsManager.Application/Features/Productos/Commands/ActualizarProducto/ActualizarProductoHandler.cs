using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Commands.ActualizarProducto;

public sealed class ActualizarProductoHandler
{
    private readonly IProductoRepository _productos;
    private readonly IUnitOfWork _unitOfWork;

    public ActualizarProductoHandler(
        IProductoRepository productos,
        IUnitOfWork unitOfWork)
    {
        _productos = productos;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> HandleAsync(
        ActualizarProductoCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        // 1. Validar identificadores.
        if (command.PerfumeriaId == Guid.Empty)
            throw new ArgumentException(
                "El identificador de la perfumería es obligatorio.");

        if (command.ProductoId == Guid.Empty)
            throw new ArgumentException(
                "El identificador del producto es obligatorio.");

        if (command.UsuarioSolicitanteId == Guid.Empty)
            throw new ArgumentException(
                "El identificador del usuario es obligatorio.");

        // 2. Validar datos obligatorios.
        if (string.IsNullOrWhiteSpace(command.Marca))
            throw new ArgumentException("La marca es obligatoria.");

        if (string.IsNullOrWhiteSpace(command.Nombre))
            throw new ArgumentException(
                "El nombre del perfume es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Concentracion))
            throw new ArgumentException(
                "La concentración es obligatoria.");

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

            if (nota.Nombre.Trim().Length > 100)
                throw new ArgumentException(
                    "El nombre de una nota no puede superar los 100 caracteres.");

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
                    "El volumen debe ser mayor que cero.");

            if (presentacion.PrecioVenta < 0)
                throw new ArgumentException(
                    "El precio de venta no puede ser negativo.");
        }

        // Debe existir al menos una presentación activa.
        if (!command.Presentaciones.Any(x => x.Activa))
            throw new ArgumentException(
                "El producto debe tener al menos una presentación activa.");

        // Evitar presentaciones duplicadas.
        var presentacionesDuplicadas = command.Presentaciones
            .GroupBy(x => new
            {
                x.Tipo,
                x.VolumenMl
            })
            .Any(x => x.Count() > 1);

        if (presentacionesDuplicadas)
            throw new InvalidOperationException(
                "No pueden enviarse presentaciones duplicadas.");

        // 5. Comprobar permisos del usuario.
        var puedeGestionar =
            await _productos.UsuarioPuedeGestionarCatalogoAsync(
                command.PerfumeriaId,
                command.UsuarioSolicitanteId,
                cancellationToken);

        if (!puedeGestionar)
        {
            throw new UnauthorizedAccessException(
                "No tienes permisos para gestionar productos en esta perfumería.");
        }

        // 6. Ejecutar la actualización dentro de una transacción.
        await _unitOfWork.EjecutarEnTransaccionAsync(async ct =>
        {
            // Obtener el producto dentro de la perfumería correspondiente.
            var producto = await _productos.ObtenerPorIdAsync(
                command.PerfumeriaId,
                command.ProductoId,
                ct);

            if (producto is null)
                throw new KeyNotFoundException(
                    "El producto no existe en esta perfumería.");

            // Evitar duplicados de marca y nombre,
            // excluyendo el producto que se está actualizando.
            var nombreExiste = await _productos.ExisteNombreAsync(
                command.PerfumeriaId,
                marca,
                nombre,
                command.ProductoId,
                ct);

            if (nombreExiste)
            {
                throw new InvalidOperationException(
                    "Ya existe otro producto con esa marca y nombre en esta perfumería.");
            }

            // Actualizar los datos generales.
            producto.ActualizarDatos(
                marca,
                nombre,
                command.Tipo,
                concentracion,
                command.Descripcion,
                command.FamiliaOlfativa);

            // Actualizar las notas olfativas.
            var notas = command.NotasOlfativas
                .Select(x => new NotaOlfativaActualizacion(
                    x.Id,
                    x.Nombre.Trim(),
                    x.Etapa))
                .ToList();

            producto.ActualizarNotasOlfativas(notas);

            // Actualizar las presentaciones.
            var presentaciones = command.Presentaciones
                .Select(x => new PresentacionActualizacion(
                    x.Id,
                    x.Tipo,
                    x.VolumenMl,
                    x.PrecioVenta,
                    x.Activa))
                .ToList();

            producto.ActualizarPresentaciones(presentaciones);

        }, cancellationToken);

        return command.ProductoId;
    }
}