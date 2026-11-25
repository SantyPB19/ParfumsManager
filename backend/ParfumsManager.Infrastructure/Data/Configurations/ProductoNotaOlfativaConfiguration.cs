
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParfumsManager.Domain.Entities;

namespace ParfumsManager.Infrastructure.Data.Configurations;

public class ProductoNotaOlfativaConfiguration
    : IEntityTypeConfiguration<ProductoNotaOlfativa>
{
    public void Configure(EntityTypeBuilder<ProductoNotaOlfativa> builder)
    {
        builder.ToTable("productos_notas_olfativas");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.ProductoId)
            .HasColumnName("producto_id")
            .IsRequired();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Etapa)
            .HasColumnName("etapa")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(x => x.Producto)
            .WithMany(x => x.NotasOlfativas)
            .HasForeignKey(x => x.ProductoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new
            {
                x.ProductoId,
                x.Etapa,
                x.Nombre
            })
            .IsUnique()
            .HasDatabaseName("ux_productos_notas_producto_etapa_nombre");
    }
}
