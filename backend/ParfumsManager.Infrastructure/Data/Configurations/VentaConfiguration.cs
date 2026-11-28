
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class VentaConfiguration : IEntityTypeConfiguration<Venta>
{
    public void Configure(EntityTypeBuilder<Venta> builder)
    {
        builder.ToTable("ventas", table =>
        {
            table.HasCheckConstraint(
                "ck_ventas_subtotal_no_negativo",
                "subtotal >= 0");

            table.HasCheckConstraint(
                "ck_ventas_descuento_no_negativo",
                "descuento_total >= 0");

            table.HasCheckConstraint(
                "ck_ventas_total_no_negativo",
                "total >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.PerfumeriaId)
            .HasColumnName("perfumeria_id")
            .IsRequired();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(x => x.FechaVenta)
            .HasColumnName("fecha_venta")
            .IsRequired();

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.DescuentoTotal)
            .HasColumnName("descuento_total")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.Property(x => x.Total)
            .HasColumnName("total")
            .HasPrecision(14, 2)
            .IsRequired();

        builder.HasOne(x => x.Perfumeria)
            .WithMany()
            .HasForeignKey(x => x.PerfumeriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Detalles)
            .WithOne(x => x.Venta)
            .HasForeignKey(x => x.VentaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
            {
                x.PerfumeriaId,
                x.FechaVenta
            })
            .HasDatabaseName("ix_ventas_perfumeria_fecha");

        builder.HasIndex(x => new
            {
                x.PerfumeriaId,
                x.UsuarioId,
                x.FechaVenta
            })
            .HasDatabaseName("ix_ventas_perfumeria_usuario_fecha");
    }
}
