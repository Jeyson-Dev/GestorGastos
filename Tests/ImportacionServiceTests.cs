using Application.DTOs.Importacion;
using Application.Interfaces.Services;
using Application.Services;

namespace Tests;

public class ImportacionServiceTests : BaseDePrueba
{
    private sealed class LectorFalso(params FilaImportacionDto[] filas) : IExcelLector
    {
        public List<FilaImportacionDto> LeerFilas(Stream archivoExcel) => [.. filas];
    }

    private static FilaImportacionDto Fila(int numero, string categoria = "Comida",
        string metodo = "Efectivo", decimal monto = 100m) => new()
    {
        NumeroFila = numero,
        EsValida = true,
        Fecha = new DateTime(2026, 3, 10),
        Monto = monto,
        CategoriaNombre = categoria,
        MetodoPagoNombre = metodo
    };

    [Fact]
    public async Task Importar_GuardaLasFilasValidasYDetallaLosErroresDeLasDemas()
    {
        var lector = new LectorFalso(
            Fila(2),
            Fila(3, categoria: "comida"), // no distingue mayúsculas
            Fila(4, categoria: "No existe"),
            Fila(5, metodo: "No existe"),
            Fila(6, monto: -10m),
            Fila(7, categoria: "Viajes")); // la categoría es de otro usuario
        var servicio = new ImportacionService(lector, Categorias, MetodosPago, Gastos);

        var resultado = await servicio.ImportarAsync(Stream.Null, Ana.Id);

        Assert.Equal(6, resultado.TotalFilas);
        Assert.Equal(2, resultado.FilasExitosas);
        Assert.Equal(4, resultado.FilasConError);
        Assert.Equal(2, Contexto.Gastos.Count());
        Assert.All(resultado.Detalle.Where(f => !f.EsValida), f => Assert.False(string.IsNullOrEmpty(f.Error)));
    }
}
