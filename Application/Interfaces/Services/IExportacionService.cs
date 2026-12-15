using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Services
{
    public interface IExportacionService
    {
        // Devuelve el archivo como bytes, listo para que el Controller lo entregue como descarga
        Task<byte[]> ExportarExcelAsync(int usuarioId);
        Task<byte[]> ExportarTxtAsync(int usuarioId);
        Task<byte[]> ExportarJsonAsync(int usuarioId);
    }
}
