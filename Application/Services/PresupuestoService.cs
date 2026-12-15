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

        public async Task<IEnumerable<PresupuestoDto>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            var presupuestos = await _presupuestoRepository.ObtenerPorUsuarioAsync(usuarioId);

            var resultado = new List<PresupuestoDto>();
            foreach (var p in presupuestos)
                resultado.Add(await MapearADtoAsync(p));

            return resultado;
        }

        public async Task<PresupuestoDto> CrearAsync(PresupuestoRequestDto dto, int usuarioId)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId)
                ?? throw new ValidationException("La categoría indicada no existe");
            if (categoria.UsuarioId != usuarioId)
                throw new ValidationException("La categoría indicada no existe");

            // Regla CU08: no puede haber dos presupuestos para la misma categoría/mes/año
            var existente = await _presupuestoRepository.ObtenerPorCategoriaYMesAsync(dto.CategoriaId, dto.Mes, dto.Anio, usuarioId);
            if (existente is not null)
                throw new BusinessRuleException("Ya existe un presupuesto para esta categoría en ese mes/año");

            var presupuesto = new Presupuesto(dto.Mes, dto.Anio, dto.MontoLimite, dto.CategoriaId, usuarioId);

            await _presupuestoRepository.AgregarAsync(presupuesto);
            await _presupuestoRepository.GuardarCambiosAsync();

            var creado = await _presupuestoRepository.ObtenerPorIdAsync(presupuesto.Id);
            return await MapearADtoAsync(creado!);
        }

        public async Task ActualizarAsync(int id, PresupuestoRequestDto dto, int usuarioId)
        {
            var presupuesto = await _presupuestoRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Presupuesto no encontrado");

            if (presupuesto.UsuarioId != usuarioId)
                throw new NotFoundException("Presupuesto no encontrado");

            presupuesto.ActualizarLimite(dto.MontoLimite);

            await _presupuestoRepository.GuardarCambiosAsync();
        }

        public async Task EliminarAsync(int id, int usuarioId)
        {
            var presupuesto = await _presupuestoRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Presupuesto no encontrado");

            if (presupuesto.UsuarioId != usuarioId)
                throw new NotFoundException("Presupuesto no encontrado");

            _presupuestoRepository.Eliminar(presupuesto);
            await _presupuestoRepository.GuardarCambiosAsync();
        }
    }
}
