using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class MovimientoInventarioDecantConfiguration
    : IEntityTypeConfiguration<MovimientoInventarioDecant>
{
    public void Configure(EntityTypeBuilder<MovimientoInventarioDecant> builder)
    {
        builder.ToTable("movimientos_inventario_decants", table =>
        {
            table.HasCheckConstraint(
                "ck_movimientos_inventario_decants_cantidad",
                "cantidad > 0");

            table.HasCheckConstraint(
                "ck_movimientos_inventario_decants_existencias",
                "unidades_anteriores >= 0 AND unidades_resultantes >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.InventarioDecantId)
            .HasColumnName("inventario_decant_id")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .HasConversion<string>()
            .HasMaxLength(30)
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

        builder.Property(x => x.PreparacionId)
            .HasColumnName("preparacion_id");

        builder.Property(x => x.Fecha)
            .HasColumnName("fecha")
            .IsRequired();

        builder.HasOne(x => x.InventarioDecant)
            .WithMany(x => x.Movimientos)
            .HasForeignKey(x => x.InventarioDecantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Preparacion)
            .WithMany(x => x.MovimientosInventario)
            .HasForeignKey(x => x.PreparacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.InventarioDecantId,
            x.Fecha
        });

        builder.HasIndex(x => x.UsuarioId);

        builder.HasIndex(x => x.PreparacionId);
    }
}