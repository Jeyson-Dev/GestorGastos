using Application.DTOs.Importacion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IImportacionService
    {
        Task<ImportacionResultadoDto> ImportarAsync(Stream archivoExcel, int usuarioId);
    }
}
