
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class PreparacionDecantConfiguration
    : IEntityTypeConfiguration<PreparacionDecant>
{
    public void Configure(EntityTypeBuilder<PreparacionDecant> builder)
    {
        builder.ToTable("preparaciones_decants", table =>
        {
            table.HasCheckConstraint(
                "ck_preparaciones_decants_unidades",
                "unidades_preparadas > 0");

            table.HasCheckConstraint(
                "ck_preparaciones_decants_volumen",
                "volumen_por_unidad_ml > 0 AND volumen_total_consumido_ml > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(x => x.BotellaAbiertaId)
            .HasColumnName("botella_abierta_id")
            .IsRequired();

        builder.Property(x => x.InventarioDecantId)
            .HasColumnName("inventario_decant_id")
            .IsRequired();

        builder.Property(x => x.UnidadesPreparadas)
            .HasColumnName("unidades_preparadas")
            .IsRequired();

        builder.Property(x => x.VolumenPorUnidadMl)
            .HasColumnName("volumen_por_unidad_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.VolumenTotalConsumidoMl)
            .HasColumnName("volumen_total_consumido_ml")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(x => x.Fecha)
            .HasColumnName("fecha")
            .IsRequired();

        builder.HasOne(x => x.BotellaAbierta)
            .WithMany(x => x.Preparaciones)
            .HasForeignKey(x => x.BotellaAbiertaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.InventarioDecant)
            .WithMany(x => x.Preparaciones)
            .HasForeignKey(x => x.InventarioDecantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.BotellaAbiertaId,
            x.Fecha
        });

        builder.HasIndex(x => new
        {
            x.InventarioDecantId,
            x.Fecha
        });

        builder.HasIndex(x => x.UsuarioId);
    }
}
