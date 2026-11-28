
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations.Pedidos;

public class PedidoDetalleConfiguration
    : IEntityTypeConfiguration<PedidoDetalle>
{
    public void Configure(EntityTypeBuilder<PedidoDetalle> builder)
    {
        builder.ToTable("pedidos_detalles", table =>
        {
            table.HasCheckConstraint(
                "ck_pedidos_detalles_cantidad_positiva",
                "cantidad > 0");

            table.HasCheckConstraint(
                "ck_pedidos_detalles_volumen_positivo",
                "volumen_ml > 0");

            table.HasCheckConstraint(
                "ck_pedidos_detalles_precio_no_negativo",
                "precio_unitario >= 0");

            table.HasCheckConstraint(
                "ck_pedidos_detalles_descuento_valido",
                "descuento_unitario >= 0 AND descuento_unitario <= precio_unitario");

            table.HasCheckConstraint(
                "ck_pedidos_detalles_totales_no_negativos",
                "subtotal >= 0 AND total >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.PedidoId)
            .HasColumnName("pedido_id")
            .IsRequired();

        builder.Property(x => x.ProductoId)
            .HasColumnName("producto_id")
            .IsRequired();

        builder.Property(x => x.PresentacionId)
            .HasColumnName("presentacion_id")
            .IsRequired();

        builder.Property(x => x.Marca)
            .HasColumnName("marca")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.NombreProducto)
            .HasColumnName("nombre_producto")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(x => x.TipoPerfume)
            .HasColumnName("tipo_perfume")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Concentracion)
            .HasColumnName("concentracion")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.TipoPresentacion)
            .HasColumnName("tipo_presentacion")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.VolumenMl)
            .HasColumnName("volumen_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.Cantidad)
            .HasColumnName("cantidad")
            .IsRequired();

        builder.Property(x => x.PrecioUnitario)
            .HasColumnName("precio_unitario")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.DescuentoUnitario)
            .HasColumnName("descuento_unitario")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.HasOne(x => x.Pedido)
            .WithMany(x => x.Detalles)
            .HasForeignKey(x => x.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Producto>()
            .WithMany()
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ProductoPresentacion>()
            .WithMany()
            .HasForeignKey(x => x.PresentacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PedidoId)
            .HasDatabaseName("ix_pedidos_detalles_pedido");

        builder.HasIndex(x => x.ProductoId)
            .HasDatabaseName("ix_pedidos_detalles_producto");

        builder.HasIndex(x => x.PresentacionId)
            .HasDatabaseName("ix_pedidos_detalles_presentacion");
    }
}
