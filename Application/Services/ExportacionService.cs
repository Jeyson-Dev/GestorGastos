using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using System.Text.Json;

namespace Application.Services
{
    public class ExportacionService : IExportacionService
    {
        private readonly IGastoRepository _gastoRepository;
        private readonly IExcelExportador _excelExportador;

        public ExportacionService(IGastoRepository gastoRepository, IExcelExportador excelExportador)
        {
            _gastoRepository = gastoRepository;
            _excelExportador = excelExportador;
        }

        public async Task<byte[]> ExportarExcelAsync(int usuarioId)
        {
            var gastos = await _gastoRepository.ObtenerPorUsuarioAsync(usuarioId);
            return _excelExportador.Generar(gastos);
        }
    }
}
