using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class AjusteBotellaAbiertaConfiguration
    : IEntityTypeConfiguration<AjusteBotellaAbierta>
{
    public void Configure(EntityTypeBuilder<AjusteBotellaAbierta> builder)
    {
        builder.ToTable("ajustes_botellas_abiertas", table =>
        {
            table.HasCheckConstraint(
                "ck_ajustes_botellas_abiertas_volumenes",
                "volumen_anterior_ml >= 0 AND volumen_resultante_ml >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.BotellaAbiertaId)
            .HasColumnName("botella_abierta_id")
            .IsRequired();

        builder.Property(x => x.VolumenAnteriorMl)
            .HasColumnName("volumen_anterior_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.VolumenResultanteMl)
            .HasColumnName("volumen_resultante_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.DiferenciaMl)
            .HasColumnName("diferencia_ml")
            .HasPrecision(8, 2)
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

        builder.HasOne(x => x.BotellaAbierta)
            .WithMany(x => x.Ajustes)
            .HasForeignKey(x => x.BotellaAbiertaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
        {
            x.BotellaAbiertaId,
            x.Fecha
        });

        builder.HasIndex(x => x.UsuarioId);
    }
}