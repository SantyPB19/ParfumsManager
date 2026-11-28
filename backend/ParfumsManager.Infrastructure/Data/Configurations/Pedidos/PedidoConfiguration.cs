
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Data.Configurations.Pedidos;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("pedidos", table =>
        {
            table.HasCheckConstraint(
                "ck_pedidos_subtotal_no_negativo",
                "subtotal >= 0");

            table.HasCheckConstraint(
                "ck_pedidos_descuento_valido",
                "descuento_total >= 0 AND descuento_total <= subtotal");

            table.HasCheckConstraint(
                "ck_pedidos_domicilio_no_negativo",
                "costo_domicilio >= 0");

            table.HasCheckConstraint(
                "ck_pedidos_total_no_negativo",
                "total >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.PerfumeriaId)
            .HasColumnName("perfumeria_id")
            .IsRequired();

        builder.Property(x => x.NumeroPedido)
            .HasColumnName("numero_pedido")
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.UsuarioCreadorId)
            .HasColumnName("usuario_creador_id")
            .IsRequired();

        builder.Property(x => x.ClienteUsuarioId)
            .HasColumnName("cliente_usuario_id");

        builder.Property(x => x.ClienteNombre)
            .HasColumnName("cliente_nombre")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ClienteTelefono)
            .HasColumnName("cliente_telefono")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.ClienteCorreo)
            .HasColumnName("cliente_correo")
            .HasMaxLength(254);

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.DescuentoTotal)
            .HasColumnName("descuento_total")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.CostoDomicilio)
            .HasColumnName("costo_domicilio")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.MetodoPago)
            .HasColumnName("metodo_pago")
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.EstadoPago)
            .HasColumnName("estado_pago")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.VentaId)
            .HasColumnName("venta_id");

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(x => x.FechaActualizacion)
            .HasColumnName("fecha_actualizacion");

        builder.Property(x => x.FechaConfirmacion)
            .HasColumnName("fecha_confirmacion");

        builder.Property(x => x.FechaRecogida)
            .HasColumnName("fecha_recogida");

        builder.Property(x => x.FechaEntrega)
            .HasColumnName("fecha_entrega");

        builder.Property(x => x.FechaCancelacion)
            .HasColumnName("fecha_cancelacion");

        builder.Property(x => x.MotivoCancelacion)
            .HasColumnName("motivo_cancelacion")
            .HasMaxLength(500);

        builder.HasOne(x => x.Perfumeria)
            .WithMany()
            .HasForeignKey(x => x.PerfumeriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UsuarioCreadorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.ClienteUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Venta>()
            .WithOne()
            .HasForeignKey<Pedido>(x => x.VentaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Detalles)
            .WithOne(x => x.Pedido)
            .HasForeignKey(x => x.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.PerfumeriaId,
            x.NumeroPedido
        })
        .IsUnique()
        .HasDatabaseName("ux_pedidos_perfumeria_numero");

        builder.HasIndex(x => new
        {
            x.PerfumeriaId,
            x.Estado,
            x.FechaCreacion
        })
        .HasDatabaseName("ix_pedidos_perfumeria_estado_fecha");

        builder.HasIndex(x => new
        {
            x.PerfumeriaId,
            x.FechaCreacion
        })
        .HasDatabaseName("ix_pedidos_perfumeria_fecha");

        builder.HasIndex(x => x.ClienteUsuarioId)
            .HasDatabaseName("ix_pedidos_cliente_usuario");
    }
}
