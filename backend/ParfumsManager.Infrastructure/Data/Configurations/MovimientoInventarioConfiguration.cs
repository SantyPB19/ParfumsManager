
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public sealed class MovimientoInventarioConfiguration
    : IEntityTypeConfiguration<MovimientoInventario>
{
    public void Configure(EntityTypeBuilder<MovimientoInventario> builder)
    {
        builder.ToTable("movimientos_inventario", table =>
        {
            table.HasCheckConstraint(
                "ck_movimientos_inventario_cantidad_positiva",
                "\"cantidad\" > 0");

            table.HasCheckConstraint(
                "ck_movimientos_inventario_existencias_no_negativas",
                "\"unidades_anteriores\" >= 0 AND \"unidades_resultantes\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.InventarioProductoId)
            .HasColumnName("inventario_producto_id")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Cantidad)
            .HasColumnName("cantidad")
            .IsRequired();

        builder.Property(x => x.UnidadesAnteriores)
            .HasColumnName("unidades_anteriores")
            .IsRequired();

        builder.Property(x => x.UnidadesResultantes)
            .HasColumnName("unidades_resultantes")
            .IsRequired();

        builder.Property(x => x.Motivo)
            .HasColumnName("motivo")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(x => x.Fecha)
            .HasColumnName("fecha")
            .IsRequired();

        builder.HasOne(x => x.InventarioProducto)
            .WithMany(x => x.Movimientos)
            .HasForeignKey(x => x.InventarioProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.InventarioProductoId, x.Fecha })
            .HasDatabaseName("ix_movimientos_inventario_inventario_fecha");

        builder.HasIndex(x => x.UsuarioId)
            .HasDatabaseName("ix_movimientos_inventario_usuario");
    }
}
