using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.MetodoPago;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class MetodoPagoService : IMetodoPagoService
    {
        private readonly IMetodoPagoRepository _metodoPagoRepository;

        public MetodoPagoService(IMetodoPagoRepository metodoPagoRepository)
        {
            _metodoPagoRepository = metodoPagoRepository;
        }

        public async Task<IEnumerable<MetodoPagoDto>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            var metodos = await _metodoPagoRepository.ObtenerPorUsuarioAsync(usuarioId);

            return metodos.Select(m => new MetodoPagoDto { Id = m.Id, Nombre = m.Nombre, Icono = m.Icono });
        }

        public async Task<MetodoPagoDto> CrearAsync(MetodoPagoRequestDto dto, int usuarioId)
        {
            if (await _metodoPagoRepository.ExisteNombreDuplicadoAsync(dto.Nombre, usuarioId))
                throw new BusinessRuleException("Ya existe un método de pago con ese nombre");

            var metodoPago = new MetodoPago(dto.Nombre, usuarioId, dto.Icono);

            await _metodoPagoRepository.AgregarAsync(metodoPago);
            await _metodoPagoRepository.GuardarCambiosAsync();

            return new MetodoPagoDto { Id = metodoPago.Id, Nombre = metodoPago.Nombre, Icono = metodoPago.Icono };
        }
    }
}
