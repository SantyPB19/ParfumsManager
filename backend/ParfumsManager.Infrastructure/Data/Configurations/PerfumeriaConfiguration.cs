using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class PerfumeriaConfiguration : IEntityTypeConfiguration<Perfumeria>
{
    public void Configure(EntityTypeBuilder<Perfumeria> builder)
    {
        builder.ToTable("perfumerias");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.NombreComercial).HasColumnName("nombre_comercial").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(160).IsRequired();
        builder.Property(x => x.NombreLegal).HasColumnName("nombre_legal").HasMaxLength(180);
        builder.Property(x => x.Nit).HasColumnName("nit").HasMaxLength(30);
        builder.Property(x => x.TelefonoContacto).HasColumnName("telefono_contacto").HasMaxLength(30);
        builder.Property(x => x.CorreoContacto).HasColumnName("correo_contacto").HasMaxLength(254);
        builder.Property(x => x.Activa).HasColumnName("activa").IsRequired();
        builder.Property(x => x.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        builder.Property(x => x.FechaActualizacion).HasColumnName("fecha_actualizacion");

        builder.HasIndex(x => x.Slug).IsUnique().HasDatabaseName("ux_perfumerias_slug");
        builder.HasIndex(x => x.Nit).IsUnique().HasDatabaseName("ux_perfumerias_nit").HasFilter("nit IS NOT NULL");
    }
}
