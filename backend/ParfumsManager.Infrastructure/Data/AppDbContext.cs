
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

    public DbSet<PerfumeriaUsuario> PerfumeriasUsuarios => Set<PerfumeriaUsuario>();

    public DbSet<InvitacionPerfumeria> InvitacionesPerfumeria => Set<InvitacionPerfumeria>();

    public DbSet<Producto> Productos => Set<Producto>();

    public DbSet<ProductoNotaOlfativa> ProductosNotasOlfativas => Set<ProductoNotaOlfativa>();

    public DbSet<ProductoPresentacion> ProductosPresentaciones => Set<ProductoPresentacion>();

    public DbSet<InventarioProducto> InventariosProductos => Set<InventarioProducto>();

    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

    public DbSet<BotellaAbierta> BotellasAbiertas => Set<BotellaAbierta>();

    public DbSet<AjusteBotellaAbierta> AjustesBotellasAbiertas => Set<AjusteBotellaAbierta>();

    public DbSet<InventarioDecant> InventariosDecants => Set<InventarioDecant>();

    public DbSet<PreparacionDecant> PreparacionesDecants => Set<PreparacionDecant>();

    public DbSet<MovimientoInventarioDecant> MovimientosInventarioDecants
        => Set<MovimientoInventarioDecant>();

    public DbSet<Venta> Ventas => Set<Venta>();

    public DbSet<VentaDetalle> VentasDetalles => Set<VentaDetalle>();

    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public DbSet<PedidoDetalle> PedidosDetalles => Set<PedidoDetalle>();

    public DbSet<PedidoEntrega> PedidosEntregas => Set<PedidoEntrega>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("usuarios");

        builder.Entity<IdentityRole<Guid>>().ToTable("roles_sistema");

        builder.Entity<IdentityUserRole<Guid>>().ToTable("usuarios_roles_sistema");

        builder.Entity<IdentityUserClaim<Guid>>().ToTable("usuarios_claims");

        builder.Entity<IdentityUserLogin<Guid>>().ToTable("usuarios_logins");

        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("roles_sistema_claims");

        builder.Entity<IdentityUserToken<Guid>>().ToTable("usuarios_tokens");

        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
