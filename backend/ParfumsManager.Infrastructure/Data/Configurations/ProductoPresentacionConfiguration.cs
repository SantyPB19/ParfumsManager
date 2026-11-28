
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
                "ck_productos_presentaciones_volumen",
                "volumen_ml > 0");

            table.HasCheckConstraint(
                "ck_productos_presentaciones_precio",
                "precio_venta >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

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

        builder.HasOne(x => x.Inventario)
            .WithOne(x => x.Presentacion)
            .HasForeignKey<InventarioProducto>(x => x.PresentacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.InventarioDecant)
            .WithOne(x => x.Presentacion)
            .HasForeignKey<InventarioDecant>(x => x.PresentacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.ProductoId,
            x.Tipo,
            x.VolumenMl
        })
        .IsUnique()
        .HasFilter("activa = TRUE");

        builder.HasIndex(x => x.ProductoId);
    }
}
