using Application.DTOs.Importacion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IExcelLector
    {
        // Lee el archivo crudo y devuelve filas SIN VALIDAR (solo lo que dice el Excel)
        List<FilaImportacionDto> LeerFilas(Stream archivoExcel);
    }
}
