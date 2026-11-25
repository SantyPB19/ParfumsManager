
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class InvitacionPerfumeriaConfiguration
    : IEntityTypeConfiguration<InvitacionPerfumeria>
{
    public void Configure(EntityTypeBuilder<InvitacionPerfumeria> builder)
    {
        builder.ToTable("invitaciones_perfumeria");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.PerfumeriaId)
            .HasColumnName("perfumeria_id")
            .IsRequired();

        builder.Property(x => x.Correo)
            .HasColumnName("correo")
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(x => x.CorreoNormalizado)
            .HasColumnName("correo_normalizado")
            .HasMaxLength(254)
            .IsRequired();

        builder.Property(x => x.Rol)
            .HasColumnName("rol")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.TokenHash)
            .HasColumnName("token_hash")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(x => x.UsuarioInvitadorId)
            .HasColumnName("usuario_invitador_id")
            .IsRequired();

        builder.Property(x => x.UsuarioAceptanteId)
            .HasColumnName("usuario_aceptante_id");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.FechaCreacion)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(x => x.FechaExpiracion)
            .HasColumnName("fecha_expiracion")
            .IsRequired();

        builder.Property(x => x.FechaRespuesta)
            .HasColumnName("fecha_respuesta");

        // Relación con la perfumería.
        builder.HasOne<Perfumeria>()
            .WithMany()
            .HasForeignKey(x => x.PerfumeriaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Usuario que envió la invitación.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UsuarioInvitadorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Usuario que aceptó la invitación.
        // Esta relación es opcional.
        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UsuarioAceptanteId)
            .OnDelete(DeleteBehavior.Restrict);

        // El hash del token debe ser único.
        builder.HasIndex(x => x.TokenHash)
            .IsUnique()
            .HasDatabaseName("ux_invitaciones_perfumeria_token_hash");

        // Una perfumería solo puede tener una invitación
        // pendiente por cada correo.
        builder.HasIndex(x => new
            {
                x.PerfumeriaId,
                x.CorreoNormalizado
            })
            .IsUnique()
            .HasDatabaseName("ux_invitaciones_perfumeria_correo_pendiente")
            .HasFilter("\"estado\" = 'Pendiente'");

        // Búsqueda de invitaciones por perfumería y estado.
        builder.HasIndex(x => new
            {
                x.PerfumeriaId,
                x.Estado
            })
            .HasDatabaseName("ix_invitaciones_perfumeria_estado");

        // Búsqueda de invitaciones recibidas por correo.
        builder.HasIndex(x => x.CorreoNormalizado)
            .HasDatabaseName("ix_invitaciones_perfumeria_correo");
    }
}
