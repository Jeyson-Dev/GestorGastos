using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Reportes;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;

namespace Application.Services
{
    
    public class ReporteService : IReporteService
    {
        private readonly IGastoRepository _gastoRepository;

        public ReporteService(IGastoRepository gastoRepository)
        {
            _gastoRepository = gastoRepository;
        }

        public async Task<ReporteMensualDto> ObtenerReporteMensualAsync(int usuarioId, int mes, int anio)
        {
            var gastosDelMes = (await _gastoRepository.ObtenerPorUsuarioYMesAsync(usuarioId, mes, anio)).ToList();

            // Calcula mes anterior, manejando el caso de enero -> diciembre del año pasado
            var mesAnterior = mes == 1 ? 12 : mes - 1;
            var anioMesAnterior = mes == 1 ? anio - 1 : anio;
            var gastosMesAnterior = (await _gastoRepository.ObtenerPorUsuarioYMesAsync(usuarioId, mesAnterior, anioMesAnterior)).ToList();

            var totalActual = gastosDelMes.Sum(g => g.Monto);
            var totalAnterior = gastosMesAnterior.Sum(g => g.Monto);

            // Evita división entre cero si el mes anterior no tuvo gastos
            var diferenciaPorcentual = totalAnterior > 0
                ? Math.Round(((totalActual - totalAnterior) / totalAnterior) * 100, 2)
                : 0;

            // Agrupa gastos por categoría para el desglose
            var desglose = gastosDelMes
                .GroupBy(g => g.Categoria.Nombre)
                .Select(grupo => new DesgloseCategoriaDto
                {
                    CategoriaNombre = grupo.Key,
                    Total = grupo.Sum(g => g.Monto),
                    Porcentaje = totalActual > 0 ? Math.Round((grupo.Sum(g => g.Monto) / totalActual) * 100, 2) : 0
                })
                .OrderByDescending(d => d.Total)
                .ToList();

            // Top categorías: las 3 con mayor gasto, solo nombres
            var topCategorias = desglose.Take(3).Select(d => d.CategoriaNombre).ToList();

            return new ReporteMensualDto
            {
                Mes = mes,
                Anio = anio,
                TotalGastado = totalActual,
                TotalMesAnterior = totalAnterior,
                DiferenciaPorcentual = diferenciaPorcentual,
                DesglosePorCategoria = desglose,
                TopCategorias = topCategorias
            };
        }
    }
}
