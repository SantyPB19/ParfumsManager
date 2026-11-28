
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Data.Configurations.Pedidos;

public class PedidoEntregaConfiguration
    : IEntityTypeConfiguration<PedidoEntrega>
{
    public void Configure(EntityTypeBuilder<PedidoEntrega> builder)
    {
        builder.ToTable("pedidos_entregas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.PedidoId)
            .HasColumnName("pedido_id")
            .IsRequired();

        builder.Property(x => x.Direccion)
            .HasColumnName("direccion")
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(x => x.Ciudad)
            .HasColumnName("ciudad")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Barrio)
            .HasColumnName("barrio")
            .HasMaxLength(100);

        builder.Property(x => x.Indicaciones)
            .HasColumnName("indicaciones")
            .HasMaxLength(500);

        builder.Property(x => x.DomiciliarioId)
            .HasColumnName("domiciliario_id");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        builder.Property(x => x.FechaAsignacion)
            .HasColumnName("fecha_asignacion");

        builder.Property(x => x.FechaRecogida)
            .HasColumnName("fecha_recogida");

        builder.Property(x => x.FechaEntrega)
            .HasColumnName("fecha_entrega");

        builder.Property(x => x.UltimaNovedad)
            .HasColumnName("ultima_novedad")
            .HasMaxLength(500);

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(x => x.FechaActualizacion)
            .HasColumnName("fecha_actualizacion");

        builder.HasOne(x => x.Pedido)
            .WithOne(x => x.Entrega)
            .HasForeignKey<PedidoEntrega>(x => x.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.DomiciliarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PedidoId)
            .IsUnique()
            .HasDatabaseName("ux_pedidos_entregas_pedido");

        builder.HasIndex(x => new
        {
            x.DomiciliarioId,
            x.Estado
        })
        .HasDatabaseName("ix_pedidos_entregas_domiciliario_estado");
    }
}
