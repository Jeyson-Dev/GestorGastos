using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Importacion;
using Application.Interfaces.Services;
using ClosedXML.Excel;

namespace Infrastructure.Files
{
    
    public class ExcelReader : IExcelLector
    {
        // Solo lee el archivo y extrae valores crudos, columna por columna.
        // NO valida reglas de negocio (eso es trabajo del Service, no de Infrastructure).
        public List<FilaImportacionDto> LeerFilas(Stream archivoExcel)
        {
            var filas = new List<FilaImportacionDto>();

            using var workbook = new XLWorkbook(archivoExcel);
            var hoja = workbook.Worksheet(1);

            // Empieza en la fila 2 porque la fila 1 son encabezados
            // Columnas esperadas: A=Fecha, B=Categoria, C=MetodoPago, D=Monto, E=Descripcion
            var filaActual = 2;
            while (!hoja.Cell(filaActual, 1).IsEmpty())
            {
                var fila = new FilaImportacionDto { NumeroFila = filaActual };

                // Intentamos parsear cada valor; si algo falla, marcamos la fila como inválida aquí mismo
                var fechaTexto = hoja.Cell(filaActual, 1).GetString();
                var categoriaTexto = hoja.Cell(filaActual, 2).GetString();
                var metodoPagoTexto = hoja.Cell(filaActual, 3).GetString();
                var montoTexto = hoja.Cell(filaActual, 4).GetString();
                var descripcionTexto = hoja.Cell(filaActual, 5).GetString();

                if (DateTime.TryParse(fechaTexto, out var fecha))
                    fila.Fecha = fecha;
                else
                    fila.Error = "Formato de fecha inválido";

                if (decimal.TryParse(montoTexto, out var monto))
                    fila.Monto = monto;
                else
                    fila.Error ??= "Formato de monto inválido";

                fila.CategoriaNombre = categoriaTexto;
                fila.MetodoPagoNombre = metodoPagoTexto;
                fila.Descripcion = descripcionTexto;

                fila.EsValida = fila.Error is null; // provisional: el Service revalida con reglas de negocio

                filas.Add(fila);
                filaActual++;
            }

            return filas;
        }
    }
}
