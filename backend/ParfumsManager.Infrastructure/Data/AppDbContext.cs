
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Perfumeria> Perfumerias => Set<Perfumeria>();

    public DbSet<PerfumeriaUsuario> PerfumeriasUsuarios
        => Set<PerfumeriaUsuario>();

    public DbSet<InvitacionPerfumeria> InvitacionesPerfumeria
        => Set<InvitacionPerfumeria>();

    public DbSet<Producto> Productos => Set<Producto>();

    public DbSet<ProductoNotaOlfativa> ProductosNotasOlfativas
        => Set<ProductoNotaOlfativa>();

    public DbSet<ProductoPresentacion> ProductosPresentaciones
        => Set<ProductoPresentacion>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Tablas de Identity.
        builder.Entity<ApplicationUser>().ToTable("usuarios");
        builder.Entity<IdentityRole<Guid>>().ToTable("roles_sistema");
        builder.Entity<IdentityUserRole<Guid>>().ToTable("usuarios_roles_sistema");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("usuarios_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("usuarios_logins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("roles_sistema_claims");

        // Esta configuración conserva el nombre original de la tabla.
        builder.Entity<IdentityUserToken<Guid>>().ToTable("usuarios_tokens");

        // Configuraciones de las entidades del proyecto.
        builder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}
