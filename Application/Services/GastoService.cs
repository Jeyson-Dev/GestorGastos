using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Gasto;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class GastoService : IGastoService
    {
        private readonly IGastoRepository _gastoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMetodoPagoRepository _metodoPagoRepository;

        public GastoService(
            IGastoRepository gastoRepository,
            ICategoriaRepository categoriaRepository,
            IMetodoPagoRepository metodoPagoRepository)
        {
            _gastoRepository = gastoRepository;
            _categoriaRepository = categoriaRepository;
            _metodoPagoRepository = metodoPagoRepository;
        }

        public async Task<IEnumerable<GastoDto>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            var gastos = await _gastoRepository.ObtenerPorUsuarioAsync(usuarioId);
            return gastos.Select(MapearADto);
        }

        public async Task<GastoDto> ObtenerPorIdAsync(int id, int usuarioId)
        {
            var gasto = await _gastoRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Gasto no encontrado");

            if (gasto.UsuarioId != usuarioId)
                throw new NotFoundException("Gasto no encontrado"); // oculta existencia a otros usuarios

            return MapearADto(gasto);
        }
    }
}
