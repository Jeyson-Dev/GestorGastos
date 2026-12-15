using Application.DTOs.Presupuesto;
using Application.Exceptions;
using Application.Services;

namespace Tests;

public class PresupuestoServiceTests : BaseDePrueba
{
    private PresupuestoService Servicio => new(Presupuestos, Categorias, Gastos);

    private PresupuestoRequestDto Solicitud(int mes = 3) => new()
    {
        Mes = mes,
        Anio = 2026,
        MontoLimite = 1000m,
        CategoriaId = Comida.Id
    };

    // Los límites exactos y el valor justo debajo de cada uno
    [Theory]
    [InlineData(499.99, "Normal")]
    [InlineData(500, "50%")]
    [InlineData(799.99, "50%")]
    [InlineData(800, "80%")]
    [InlineData(999.99, "80%")]
    [InlineData(1000, "100%")]
    [InlineData(1500, "100%")]
    public async Task NivelDeAlerta_CambiaAl50_80Y100PorCiento(decimal gastado, string nivelEsperado)
    {
        RegistrarGasto(gastado, new DateTime(2026, 3, 10));

        var presupuesto = await Servicio.CrearAsync(Solicitud(), Ana.Id);

        Assert.Equal(nivelEsperado, presupuesto.NivelAlerta);
        Assert.Equal(gastado, presupuesto.GastoActual);
    }

    [Fact]
    public async Task GastoActual_SoloCuentaLaCategoriaYElMesDelPresupuesto()
    {
        RegistrarGasto(300m, new DateTime(2026, 3, 10));
        RegistrarGasto(900m, new DateTime(2026, 2, 28));
        RegistrarGasto(900m, new DateTime(2025, 3, 10));
        RegistrarGasto(900m, new DateTime(2026, 3, 10), Transporte);

        var presupuesto = await Servicio.CrearAsync(Solicitud(), Ana.Id);

        Assert.Equal(300m, presupuesto.GastoActual);
        Assert.Equal(30m, presupuesto.PorcentajeConsumido);
    }

    [Fact]
    public async Task Crear_RepetidoParaLaMismaCategoriaYMes_SeRechaza()
    {
        await Servicio.CrearAsync(Solicitud(), Ana.Id);

        await Assert.ThrowsAsync<BusinessRuleException>(() => Servicio.CrearAsync(Solicitud(), Ana.Id));
        await Servicio.CrearAsync(Solicitud(mes: 4), Ana.Id); // otro mes sí se permite
        Assert.Equal(2, Contexto.Presupuestos.Count());
    }

    [Fact]
    public async Task Crear_ConCategoriaDeOtroUsuario_SeRechaza()
    {
        var solicitud = Solicitud();
        solicitud.CategoriaId = CategoriaDeLuis.Id;

        await Assert.ThrowsAsync<ValidationException>(() => Servicio.CrearAsync(solicitud, Ana.Id));
    }

    [Fact]
    public async Task Excedidos_SoloDevuelveLosQueLleganAl100PorCiento()
    {
        await Servicio.CrearAsync(Solicitud(), Ana.Id);
        var deTransporte = Solicitud();
        deTransporte.CategoriaId = Transporte.Id;
        await Servicio.CrearAsync(deTransporte, Ana.Id);
        RegistrarGasto(1200m, new DateTime(2026, 3, 10));
        RegistrarGasto(900m, new DateTime(2026, 3, 10), Transporte);

        var excedidos = await Servicio.ObtenerExcedidosAsync(Ana.Id, 3, 2026);

        Assert.Equal("Comida", Assert.Single(excedidos).CategoriaNombre);
    }
}
