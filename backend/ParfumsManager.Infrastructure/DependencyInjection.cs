
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ParfumsManager.Application.Abstractions.Authentication;
using ParfumsManager.Application.Abstractions.Persistence;
using ParfumsManager.Infrastructure.Data;
using ParfumsManager.Infrastructure.Identity.Services;
using ParfumsManager.Infrastructure.Persistence;
using ParfumsManager.Infrastructure.Persistence.Repositories;

namespace ParfumsManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repositorios.
        services.AddScoped<IPerfumeriaRepository, PerfumeriaRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<
            IInvitacionPerfumeriaRepository,
            InvitacionPerfumeriaRepository>();

        // Transacciones.
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Autenticación e identidad.
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IProductoRepository, ProductoRepository>();


        return services;
    }
}
