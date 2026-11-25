using Microsoft.Extensions.DependencyInjection;
using ParfumsManager.Application.Features.Auth.Commands.IniciarSesion;
using ParfumsManager.Application.Features.Auth.Commands.RegistrarUsuario;
using ParfumsManager.Application.Features.Auth.Queries.ObtenerPerfil;
using ParfumsManager.Application.Features.Perfumerias.Commands;
using ParfumsManager.Application.Features.Perfumerias.Commands.Invitaciones;
using ParfumsManager.Application.Features.Perfumerias.Commands.Miembros;
using ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMisPerfumerias;
using ParfumsManager.Application.Features.Perfumerias.Queries.ObtenerMiembrosPerfumeria;
using ParfumsManager.Application.Features.Productos.Commands.ActualizarProducto;
using ParfumsManager.Application.Features.Productos.Commands.CrearProducto;
using ParfumsManager.Application.Features.Productos.Queries.ObtenerCatalogo;

namespace ParfumsManager.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Perfumerías.
        services.AddScoped<CrearPerfumeriaHandler>();
        services.AddScoped<ObtenerMisPerfumeriasHandler>();
        services.AddScoped<ObtenerMiembrosPerfumeriaHandler>();

        // Invitaciones.
        services.AddScoped<CrearInvitacionHandler>();
        services.AddScoped<CancelarInvitacionHandler>();
        services.AddScoped<AceptarInvitacionHandler>();
        services.AddScoped<RechazarInvitacionHandler>();

        // Membresías.
        services.AddScoped<GestionarMembresiaHandler>();

        // Autenticación.
        services.AddScoped<RegistrarUsuarioHandler>();
        services.AddScoped<IniciarSesionHandler>();
        services.AddScoped<ObtenerPerfilHandler>();

        // Catálogo de productos.
        services.AddScoped<ObtenerCatalogoHandler>();
        services.AddScoped<CrearProductoHandler>();
        services.AddScoped<ActualizarProductoHandler>();

        return services;
    }
}