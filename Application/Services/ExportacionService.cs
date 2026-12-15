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

        public async Task<byte[]> ExportarTxtAsync(int usuarioId)
        {
            var gastos = await _gastoRepository.ObtenerPorUsuarioAsync(usuarioId);

            var sb = new StringBuilder();
            sb.AppendLine("Fecha\tCategoria\tMetodoPago\tMonto\tDescripcion");

            foreach (var g in gastos)
                sb.AppendLine($"{g.Fecha:yyyy-MM-dd}\t{g.Categoria.Nombre}\t{g.MetodoPago.Nombre}\t{g.Monto}\t{g.Descripcion}");

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportarJsonAsync(int usuarioId)
        {
            var gastos = await _gastoRepository.ObtenerPorUsuarioAsync(usuarioId);

            var datos = gastos.Select(g => new
            {
                g.Fecha,
                Categoria = g.Categoria.Nombre,
                MetodoPago = g.MetodoPago.Nombre,
                g.Monto,
                g.Descripcion
            });

            var json = JsonSerializer.Serialize(datos, new JsonSerializerOptions { WriteIndented = true });
            return Encoding.UTF8.GetBytes(json);
        }
    }
}
