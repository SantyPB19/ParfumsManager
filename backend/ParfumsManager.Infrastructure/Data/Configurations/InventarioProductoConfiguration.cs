
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public sealed class InventarioProductoConfiguration
    : IEntityTypeConfiguration<InventarioProducto>
{
    public void Configure(EntityTypeBuilder<InventarioProducto> builder)
    {
        builder.ToTable("inventarios_productos", table =>
        {
            table.HasCheckConstraint(
                "ck_inventarios_productos_unidades_no_negativas",
                "\"unidades_disponibles\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.PresentacionId)
            .HasColumnName("presentacion_id")
            .IsRequired();

        builder.Property(x => x.UnidadesDisponibles)
            .HasColumnName("unidades_disponibles")
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(x => x.FechaActualizacion)
            .HasColumnName("fecha_actualizacion");

        builder.HasOne(x => x.Presentacion)
            .WithOne(x => x.Inventario)
            .HasForeignKey<InventarioProducto>(x => x.PresentacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.PresentacionId)
            .IsUnique()
            .HasDatabaseName("ux_inventarios_productos_presentacion");
    }
}
