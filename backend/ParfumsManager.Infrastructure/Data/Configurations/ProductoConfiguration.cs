
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.ToTable("productos");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.PerfumeriaId)
            .HasColumnName("perfumeria_id")
            .IsRequired();

        builder.Property(x => x.Marca)
            .HasColumnName("marca")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.Concentracion)
            .HasColumnName("concentracion")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(1500);

        builder.Property(x => x.FamiliaOlfativa)
            .HasColumnName("familia_olfativa")
            .HasMaxLength(100);

        builder.Property(x => x.Activo)
            .HasColumnName("activo")
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(x => x.FechaActualizacion)
            .HasColumnName("fecha_actualizacion");

        // Columnas calculadas para normalizar marca y nombre.
        builder.Property<string>("MarcaNormalizada")
            .HasColumnName("marca_normalizada")
            .HasComputedColumnSql("lower(trim(marca))", stored: true);

        builder.Property<string>("NombreNormalizado")
            .HasColumnName("nombre_normalizado")
            .HasComputedColumnSql("lower(trim(nombre))", stored: true);

        builder.HasOne(x => x.Perfumeria)
            .WithMany(x => x.Productos)
            .HasForeignKey(x => x.PerfumeriaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índice para búsquedas por nombre.
        builder.HasIndex(x => new { x.PerfumeriaId, x.Nombre })
            .HasDatabaseName("ix_productos_perfumeria_nombre");

        // Índice para filtrar catálogo por tipo y estado.
        builder.HasIndex(x => new { x.PerfumeriaId, x.Tipo, x.Activo })
            .HasDatabaseName("ix_productos_perfumeria_tipo_activo");

        // Índice único: una marca y nombre normalizados
        // no pueden repetirse dentro de una misma perfumería.
        builder.HasIndex(
                "PerfumeriaId",
                "MarcaNormalizada",
                "NombreNormalizado")
            .IsUnique()
            .HasDatabaseName("ux_productos_perfumeria_marca_nombre_normalizado");
    }
}
