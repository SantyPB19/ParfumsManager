using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class BotellaAbiertaConfiguration : IEntityTypeConfiguration<BotellaAbierta>
{
    public void Configure(EntityTypeBuilder<BotellaAbierta> builder)
    {
        builder.ToTable("botellas_abiertas", table =>
        {
            table.HasCheckConstraint(
                "ck_botellas_abiertas_volumen_inicial",
                "volumen_inicial_ml > 0");

            table.HasCheckConstraint(
                "ck_botellas_abiertas_volumen_disponible",
                "volumen_disponible_ml >= 0 AND volumen_disponible_ml <= volumen_inicial_ml");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.PerfumeriaId)
            .HasColumnName("perfumeria_id")
            .IsRequired();

        builder.Property(x => x.ProductoId)
            .HasColumnName("producto_id")
            .IsRequired();

        builder.Property(x => x.PresentacionOrigenId)
            .HasColumnName("presentacion_origen_id")
            .IsRequired();

        builder.Property(x => x.VolumenInicialMl)
            .HasColumnName("volumen_inicial_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.VolumenDisponibleMl)
            .HasColumnName("volumen_disponible_ml")
            .HasPrecision(8, 2)
            .IsRequired();

        builder.Property(x => x.UsuarioAperturaId)
            .HasColumnName("usuario_apertura_id")
            .IsRequired();

        builder.Property(x => x.FechaApertura)
            .HasColumnName("fecha_apertura")
            .IsRequired();

        builder.Property(x => x.FechaAgotamiento)
            .HasColumnName("fecha_agotamiento");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.MotivoCierre)
            .HasColumnName("motivo_cierre")
            .HasMaxLength(300);

        builder.Property(x => x.FechaCierre)
            .HasColumnName("fecha_cierre");

        builder.HasOne(x => x.PresentacionOrigen)
            .WithMany()
            .HasForeignKey(x => x.PresentacionOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.PerfumeriaId,
            x.ProductoId,
            x.Estado
        });

        builder.HasIndex(x => new
        {
            x.PerfumeriaId,
            x.Estado,
            x.VolumenDisponibleMl
        });

        builder.HasIndex(x => x.PresentacionOrigenId);
    }
}