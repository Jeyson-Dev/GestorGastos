using Application.Services;

namespace Tests;

public class ReporteServiceTests : BaseDePrueba
{
    private ReporteService Servicio => new(Gastos);

    [Fact]
    public async Task ReporteMensual_DesglosaPorCategoriaDeMayorAMenor()
    {
        RegistrarGasto(100m, new DateTime(2026, 3, 5), Transporte);
        RegistrarGasto(200m, new DateTime(2026, 3, 10));
        RegistrarGasto(100m, new DateTime(2026, 3, 20));

        var reporte = await Servicio.ObtenerReporteMensualAsync(Ana.Id, 3, 2026);

        Assert.Equal(400m, reporte.TotalGastado);
        Assert.Equal(["Comida", "Transporte"], reporte.TopCategorias);
        Assert.Equal([75m, 25m], reporte.DesglosePorCategoria.Select(d => d.Porcentaje));
    }

    [Fact]
    public async Task ReporteDeEnero_SeComparaConDiciembreDelAnioAnterior()
    {
        RegistrarGasto(200m, new DateTime(2025, 12, 15));
        RegistrarGasto(300m, new DateTime(2026, 1, 15));

        var reporte = await Servicio.ObtenerReporteMensualAsync(Ana.Id, 1, 2026);

        Assert.Equal(200m, reporte.TotalMesAnterior);
        Assert.Equal(50m, reporte.DiferenciaPorcentual);
    }

    [Fact]
    public async Task Reporte_SinGastosElMesAnterior_NoDivideEntreCero()
    {
        RegistrarGasto(300m, new DateTime(2026, 3, 15));

        var reporte = await Servicio.ObtenerReporteMensualAsync(Ana.Id, 3, 2026);

        Assert.Equal(0m, reporte.DiferenciaPorcentual);
    }
}
