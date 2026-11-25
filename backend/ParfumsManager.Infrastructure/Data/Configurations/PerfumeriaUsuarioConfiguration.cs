using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class PerfumeriaUsuarioConfiguration : IEntityTypeConfiguration<PerfumeriaUsuario>
{
    public void Configure(EntityTypeBuilder<PerfumeriaUsuario> builder)
    {
        builder.ToTable("perfumerias_usuarios", table =>
        {
            table.HasCheckConstraint(
                "ck_perfumerias_usuarios_propietario_rol",
                "(\"es_propietario\" = TRUE AND \"rol\" = 'Propietario') OR (\"es_propietario\" = FALSE AND \"rol\" <> 'Propietario')");
        });

        builder.HasKey(x => new { x.PerfumeriaId, x.UsuarioId });
        builder.Property(x => x.PerfumeriaId).HasColumnName("perfumeria_id");
        builder.Property(x => x.UsuarioId).HasColumnName("usuario_id");
        builder.Property(x => x.Rol).HasColumnName("rol").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.EsPropietario).HasColumnName("es_propietario").IsRequired();
        builder.Property(x => x.Estado).HasColumnName("estado").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.FechaIngreso).HasColumnName("fecha_ingreso").IsRequired();
        builder.Property(x => x.FechaActivacion).HasColumnName("fecha_activacion");

        builder.HasOne(x => x.Perfumeria)
            .WithMany(x => x.Usuarios)
            .HasForeignKey(x => x.PerfumeriaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany(x => x.Membresias)
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Garantiza como mÃ¡ximo un propietario activo por perfumerÃ­a.
        // La existencia de exactamente uno se garantiza en el caso de uso de creaciÃ³n/transferencia.
        builder.HasIndex(x => x.PerfumeriaId)
            .IsUnique()
            .HasDatabaseName("ux_perfumerias_usuarios_propietario_activo")
            .HasFilter("\"es_propietario\" = TRUE AND \"estado\" = 'Activa'");

        builder.HasIndex(x => new { x.UsuarioId, x.Estado })
            .HasDatabaseName("ix_perfumerias_usuarios_usuario_estado");
    }
}
