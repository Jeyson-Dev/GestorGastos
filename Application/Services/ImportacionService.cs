using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Importacion;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    
    public class ImportacionService : IImportacionService
    {
        private readonly IExcelLector _excelLector;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMetodoPagoRepository _metodoPagoRepository;
        private readonly IGastoRepository _gastoRepository;

        public ImportacionService(
            IExcelLector excelLector,
            ICategoriaRepository categoriaRepository,
            IMetodoPagoRepository metodoPagoRepository,
            IGastoRepository gastoRepository)
        {
            _excelLector = excelLector;
            _categoriaRepository = categoriaRepository;
            _metodoPagoRepository = metodoPagoRepository;
            _gastoRepository = gastoRepository;
        }
    }
}
