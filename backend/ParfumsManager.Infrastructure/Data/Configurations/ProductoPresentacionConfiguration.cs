
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class ProductoPresentacionConfiguration
    : IEntityTypeConfiguration<ProductoPresentacion>
{
    public void Configure(EntityTypeBuilder<ProductoPresentacion> builder)
    {
        builder.ToTable("productos_presentaciones", table =>
        {
            table.HasCheckConstraint(
                "ck_productos_presentaciones_volumen_positivo",
                "\"volumen_ml\" > 0");

            table.HasCheckConstraint(
                "ck_productos_presentaciones_precio_no_negativo",
                "\"precio_venta\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.ProductoId)
            .HasColumnName("producto_id")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.VolumenMl)
            .HasColumnName("volumen_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.PrecioVenta)
            .HasColumnName("precio_venta")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.Activa)
            .HasColumnName("activa")
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(x => x.FechaActualizacion)
            .HasColumnName("fecha_actualizacion");

        builder.HasOne(x => x.Producto)
            .WithMany(x => x.Presentaciones)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
            {
                x.ProductoId,
                x.Tipo,
                x.VolumenMl
            })
            .IsUnique()
            .HasDatabaseName("ux_productos_presentaciones_producto_tipo_volumen")
            .HasFilter("\"activa\" = TRUE");

        builder.HasIndex(x => x.ProductoId)
            .HasDatabaseName("ix_productos_presentaciones_producto");
    }
}
