
using ParfumsManager.Domain.Entities;
using ParfumsManager.Domain.Enums;

namespace ParfumsManager.Tests;

public class ProductoTests
{
    private static Producto CrearProducto()
    {
        return new Producto(
            Guid.NewGuid(),
            "Dior",
            "Sauvage",
            TipoPerfume.Designer,
            "Eau de Parfum");
    }

    [Fact]
    public void CrearProducto_DatosValidos_CreaProductoCorrectamente()
    {
        var producto = CrearProducto();

        Assert.NotEqual(Guid.Empty, producto.Id);
        Assert.Equal("Dior", producto.Marca);
        Assert.Equal("Sauvage", producto.Nombre);
        Assert.Equal(TipoPerfume.Designer, producto.Tipo);
        Assert.True(producto.Activo);
    }

    [Fact]
    public void CrearProducto_PerfumeriaVacia_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            new Producto(
                Guid.Empty,
                "Dior",
                "Sauvage",
                TipoPerfume.Designer,
                "EDP"));
    }

    [Fact]
    public void CrearProducto_MarcaVacia_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            new Producto(
                Guid.NewGuid(),
                " ",
                "Sauvage",
                TipoPerfume.Designer,
                "EDP"));
    }

    [Fact]
    public void CrearProducto_TipoInvalido_LanzaExcepcion()
    {
        Assert.Throws<ArgumentException>(() =>
            new Producto(
                Guid.NewGuid(),
                "Dior",
                "Sauvage",
                (TipoPerfume)999,
                "EDP"));
    }

    [Fact]
    public void AgregarNotaOlfativa_DatosValidos_AgregaNota()
    {
        var producto = CrearProducto();

        var nota = producto.AgregarNotaOlfativa(
            "Bergamota",
            EtapaNotaOlfativa.Salida);

        Assert.NotEqual(Guid.Empty, nota.Id);
        Assert.Equal("Bergamota", nota.Nombre);
        Assert.Equal(EtapaNotaOlfativa.Salida, nota.Etapa);
        Assert.Single(producto.NotasOlfativas);
    }

    [Fact]
    public void ActualizarNotasOlfativas_NotasDuplicadas_LanzaExcepcion()
    {
        var producto = CrearProducto();

        var notas = new[]
        {
            new NotaOlfativaActualizacion(
                null,
                "Bergamota",
                EtapaNotaOlfativa.Salida),

            new NotaOlfativaActualizacion(
                null,
                "Bergamota",
                EtapaNotaOlfativa.Salida)
        };

        Assert.Throws<InvalidOperationException>(() =>
            producto.ActualizarNotasOlfativas(notas));
    }

    [Fact]
    public void ActualizarNotasOlfativas_IdDeOtroProducto_LanzaExcepcion()
    {
        var producto = CrearProducto();
        var otroProducto = CrearProducto();

        var notaAjena = otroProducto.AgregarNotaOlfativa(
            "Vainilla",
            EtapaNotaOlfativa.Fondo);

        var notas = new[]
        {
            new NotaOlfativaActualizacion(
                notaAjena.Id,
                "Vainilla",
                EtapaNotaOlfativa.Fondo)
        };

        Assert.Throws<InvalidOperationException>(() =>
            producto.ActualizarNotasOlfativas(notas));
    }

    [Fact]
    public void AgregarPresentacion_DatosValidos_AgregaPresentacion()
    {
        var producto = CrearProducto();

        var presentacion = producto.AgregarPresentacion(
            TipoPresentacion.Decant,
            5m,
            15000m);

        Assert.NotEqual(Guid.Empty, presentacion.Id);
        Assert.Equal(TipoPresentacion.Decant, presentacion.Tipo);
        Assert.Equal(5m, presentacion.VolumenMl);
        Assert.Equal(15000m, presentacion.PrecioVenta);
        Assert.True(presentacion.Activa);
    }

    [Fact]
    public void AgregarPresentacion_VolumenCero_LanzaExcepcion()
    {
        var producto = CrearProducto();

        Assert.Throws<ArgumentException>(() =>
            producto.AgregarPresentacion(
                TipoPresentacion.Decant,
                0m,
                15000m));
    }

    [Fact]
    public void AgregarPresentacion_PrecioNegativo_LanzaExcepcion()
    {
        var producto = CrearProducto();

        Assert.Throws<ArgumentException>(() =>
            producto.AgregarPresentacion(
                TipoPresentacion.Decant,
                5m,
                -100m));
    }

    [Fact]
    public void AgregarPresentacion_PresentacionDuplicada_LanzaExcepcion()
    {
        var producto = CrearProducto();

        producto.AgregarPresentacion(
            TipoPresentacion.Decant,
            5m,
            15000m);

        Assert.Throws<InvalidOperationException>(() =>
            producto.AgregarPresentacion(
                TipoPresentacion.Decant,
                5m,
                18000m));
    }

    [Fact]
    public void ActualizarPresentaciones_IdDeOtroProducto_LanzaExcepcion()
    {
        var producto = CrearProducto();
        var otroProducto = CrearProducto();

        var presentacionAjena = otroProducto.AgregarPresentacion(
            TipoPresentacion.Decant,
            10m,
            25000m);

        var presentaciones = new[]
        {
            new PresentacionActualizacion(
                presentacionAjena.Id,
                TipoPresentacion.Decant,
                10m,
                25000m,
                true)
        };

        Assert.Throws<InvalidOperationException>(() =>
            producto.ActualizarPresentaciones(presentaciones));
    }
}
