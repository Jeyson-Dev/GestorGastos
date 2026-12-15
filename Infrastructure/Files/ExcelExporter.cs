using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces.Services;
using ClosedXML.Excel;
using Domain.Entities;

namespace Infrastructure.Files
{
    public class ExcelExporter : IExcelExportador
    {
        public byte[] Generar(IEnumerable<Gasto> gastos)
        {
            using var workbook = new XLWorkbook();
            var hoja = workbook.Worksheets.Add("Gastos");

            hoja.Cell(1, 1).Value = "Fecha";
            hoja.Cell(1, 2).Value = "Categoria";
            hoja.Cell(1, 3).Value = "Metodo de Pago";
            hoja.Cell(1, 4).Value = "Monto";
            hoja.Cell(1, 5).Value = "Descripcion";

            int fila = 2;
            foreach (var g in gastos)
            {
                hoja.Cell(fila, 1).Value = g.Fecha;
                hoja.Cell(fila, 2).Value = g.Categoria.Nombre;
                hoja.Cell(fila, 3).Value = g.MetodoPago.Nombre;
                hoja.Cell(fila, 4).Value = g.Monto;
                hoja.Cell(fila, 5).Value = g.Descripcion;
                fila++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
