
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;

public sealed record InvitacionCreadaResult(
    Guid InvitacionId,
    Guid PerfumeriaId,
    string Correo,
    string Rol,
    string Token,
    DateTimeOffset FechaCreacion,
    DateTimeOffset FechaExpiracion);
