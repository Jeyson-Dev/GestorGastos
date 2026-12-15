using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Reportes;

namespace Application.Interfaces.Services
{
    public interface IReporteService
    {
        Task<ReporteMensualDto> ObtenerReporteMensualAsync(int usuarioId, int mes, int anio);
    }
}
