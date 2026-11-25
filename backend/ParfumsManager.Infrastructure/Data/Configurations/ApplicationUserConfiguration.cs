using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Infrastructure.Identity;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.ToTable("usuarios");
        builder.Property(x => x.NombreCompleto).HasColumnName("nombre_completo").HasMaxLength(160).IsRequired();
        builder.Property(x => x.Activo).HasColumnName("activo").IsRequired();
        builder.Property(x => x.FechaCreacion).HasColumnName("fecha_creacion").IsRequired();
        builder.Property(x => x.FechaActualizacion).HasColumnName("fecha_actualizacion");
    }
}
