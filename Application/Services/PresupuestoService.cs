using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Presupuesto;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    
    public class PresupuestoService : IPresupuestoService
    {
        private readonly IPresupuestoRepository _presupuestoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IGastoRepository _gastoRepository;

        public PresupuestoService(
            IPresupuestoRepository presupuestoRepository,
            ICategoriaRepository categoriaRepository,
            IGastoRepository gastoRepository)
        {
            _presupuestoRepository = presupuestoRepository;
            _categoriaRepository = categoriaRepository;
            _gastoRepository = gastoRepository;
        }
    }
}
