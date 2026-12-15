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
    }
}
