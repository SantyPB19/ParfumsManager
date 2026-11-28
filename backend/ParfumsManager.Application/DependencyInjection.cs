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

using ParfumsManager.Application.Features.Pedidos.Commands.CrearPedido;
using ParfumsManager.Application.Features.Pedidos.Commands.ConfirmarPedido;
using ParfumsManager.Application.Features.Pedidos.Commands.GestionarPreparacionPedido;
using ParfumsManager.Application.Features.Pedidos.Commands.AsignarDomiciliario;
using ParfumsManager.Application.Features.Pedidos.Commands.RegistrarRecogidaPedido;
using ParfumsManager.Application.Features.Pedidos.Queries.ObtenerPedidos;
using ParfumsManager.Application.Features.Pedidos.Queries.ObtenerPedidoPorId;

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

        // Pedidos.
        services.AddScoped<CrearPedidoHandler>();
        services.AddScoped<ConfirmarPedidoHandler>();
        services.AddScoped<ObtenerPedidosHandler>();
        services.AddScoped<ObtenerPedidoPorIdHandler>();
        services.AddScoped<GestionarPreparacionPedidoHandler>();
        services.AddScoped<AsignarDomiciliarioHandler>();
        services.AddScoped<RegistrarRecogidaPedidoHandler>();

        return services;
    }
}