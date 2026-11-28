
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class InventarioDecantConfiguration
    : IEntityTypeConfiguration<InventarioDecant>
{
    public void Configure(EntityTypeBuilder<InventarioDecant> builder)
    {
        builder.ToTable("inventarios_decants", table =>
        {
            table.HasCheckConstraint(
                "ck_inventarios_decants_unidades",
                "unidades_disponibles >= 0");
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

        builder.HasIndex(x => x.PresentacionId)
            .IsUnique();
    }
}
