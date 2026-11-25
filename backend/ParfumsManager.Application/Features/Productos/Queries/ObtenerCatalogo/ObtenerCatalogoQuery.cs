
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Productos.Queries.ObtenerCatalogo;

public sealed record ObtenerCatalogoQuery(
    Guid PerfumeriaId,
    Guid UsuarioSolicitanteId,
    string? Busqueda = null,
    TipoPerfume? Tipo = null,
    string? FamiliaOlfativa = null,
    bool IncluirInactivos = false
);
