using Application.DTOs.Gasto;
using Application.Exceptions;
using Application.Services;
using Domain.Entities;

namespace Tests;

public class GastoServiceTests : BaseDePrueba
{
    private GastoService Servicio => new(Gastos, Categorias, MetodosPago);

    private GastoRequestDto Solicitud(decimal monto = 250m) => new()
    {
        Monto = monto,
        Fecha = new DateTime(2026, 3, 10),
        CategoriaId = Comida.Id,
        MetodoPagoId = Efectivo.Id,
        Descripcion = "Almuerzo"
    };

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Gasto_ConMontoNoPositivo_SeRechaza(decimal monto)
        => Assert.Throws<ArgumentException>(() => new Gasto(monto, new DateTime(2026, 3, 10), 1, 1, 1));

    [Fact]
    public void Gasto_ConFechaFutura_SeRechaza()
        => Assert.Throws<ArgumentException>(() => new Gasto(100m, DateTime.Now.AddDays(2), 1, 1, 1));

    [Fact]
    public async Task Crear_GuardaElGastoYDevuelveSusNombres()
    {
        var creado = await Servicio.CrearAsync(Solicitud(), Ana.Id);

        Assert.Equal(250m, creado.Monto);
        Assert.Equal("Comida", creado.CategoriaNombre);
        Assert.Equal("Efectivo", creado.MetodoPagoNombre);
        Assert.Single(Contexto.Gastos);
    }

    [Fact]
    public async Task Crear_ConCategoriaDeOtroUsuario_SeRechaza()
    {
        var solicitud = Solicitud();
        solicitud.CategoriaId = CategoriaDeLuis.Id;

        await Assert.ThrowsAsync<ValidationException>(() => Servicio.CrearAsync(solicitud, Ana.Id));
        Assert.Empty(Contexto.Gastos);
    }

    [Fact]
    public async Task Crear_ConMetodoDePagoDeOtroUsuario_SeRechaza()
    {
        var solicitud = Solicitud();
        solicitud.MetodoPagoId = MetodoDeLuis.Id;

        await Assert.ThrowsAsync<ValidationException>(() => Servicio.CrearAsync(solicitud, Ana.Id));
        Assert.Empty(Contexto.Gastos);
    }

    [Fact]
    public async Task GastoAjeno_NoSePuedeVerEditarNiEliminar()
    {
        var gasto = await Servicio.CrearAsync(Solicitud(), Ana.Id);

        await Assert.ThrowsAsync<NotFoundException>(() => Servicio.ObtenerPorIdAsync(gasto.Id, Luis.Id));
        await Assert.ThrowsAsync<NotFoundException>(() => Servicio.ActualizarAsync(gasto.Id, Solicitud(1m), Luis.Id));
        await Assert.ThrowsAsync<NotFoundException>(() => Servicio.EliminarAsync(gasto.Id, Luis.Id));
        Assert.Equal(250m, Assert.Single(Contexto.Gastos).Monto);
    }
}
