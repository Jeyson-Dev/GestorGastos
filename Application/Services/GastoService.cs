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

        public async Task<GastoDto> CrearAsync(GastoRequestDto dto, int usuarioId)
        {
            // Validación cruzada 1: la categoría debe existir Y pertenecer al usuario
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId)
                ?? throw new ValidationException("La categoría indicada no existe");
            if (categoria.UsuarioId != usuarioId)
                throw new ValidationException("La categoría indicada no existe");

            // Validación cruzada 2: el método de pago debe existir Y pertenecer al usuario
            var metodoPago = await _metodoPagoRepository.ObtenerPorIdAsync(dto.MetodoPagoId)
                ?? throw new ValidationException("El método de pago indicado no existe");
            if (metodoPago.UsuarioId != usuarioId)
                throw new ValidationException("El método de pago indicado no existe");

            // El monto positivo y la fecha válida se validan DENTRO del constructor de Gasto (Domain)
            var gasto = new Gasto(dto.Monto, dto.Fecha, dto.CategoriaId, dto.MetodoPagoId, usuarioId, dto.Descripcion);

            await _gastoRepository.AgregarAsync(gasto);
            await _gastoRepository.GuardarCambiosAsync();

            // Recargamos con Include para tener CategoriaNombre/MetodoPagoNombre listos
            var gastoCompleto = await _gastoRepository.ObtenerPorIdAsync(gasto.Id);
            return MapearADto(gastoCompleto!);
        }

        public async Task ActualizarAsync(int id, GastoRequestDto dto, int usuarioId)
        {
            var gasto = await _gastoRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Gasto no encontrado");

            if (gasto.UsuarioId != usuarioId)
                throw new NotFoundException("Gasto no encontrado");

            var categoria = await _categoriaRepository.ObtenerPorIdAsync(dto.CategoriaId)
                ?? throw new ValidationException("La categoría indicada no existe");
            if (categoria.UsuarioId != usuarioId)
                throw new ValidationException("La categoría indicada no existe");

            var metodoPago = await _metodoPagoRepository.ObtenerPorIdAsync(dto.MetodoPagoId)
                ?? throw new ValidationException("El método de pago indicado no existe");
            if (metodoPago.UsuarioId != usuarioId)
                throw new ValidationException("El método de pago indicado no existe");

            gasto.Actualizar(dto.Monto, dto.Fecha, dto.CategoriaId, dto.MetodoPagoId, dto.Descripcion);

            await _gastoRepository.GuardarCambiosAsync();
        }

        public async Task EliminarAsync(int id, int usuarioId)
        {
            var gasto = await _gastoRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Gasto no encontrado");

            if (gasto.UsuarioId != usuarioId)
                throw new NotFoundException("Gasto no encontrado");

            _gastoRepository.Eliminar(gasto);
            await _gastoRepository.GuardarCambiosAsync();
        }

        // Centraliza el mapeo Entidad -> DTO para no repetirlo en cada método
        private static GastoDto MapearADto(Gasto gasto) => new()
        {
            Id = gasto.Id,
            Monto = gasto.Monto,
            Fecha = gasto.Fecha,
            Descripcion = gasto.Descripcion,
            CategoriaId = gasto.CategoriaId,
            CategoriaNombre = gasto.Categoria.Nombre,
            MetodoPagoId = gasto.MetodoPagoId,
            MetodoPagoNombre = gasto.MetodoPago.Nombre
        };

        public async Task<IEnumerable<GastoDto>> ObtenerFiltradosAsync(int usuarioId, int? categoriaId, DateTime? desde, DateTime? hasta)
        {
            var gastos = await _gastoRepository.ObtenerFiltradosAsync(usuarioId, categoriaId, desde, hasta);
            return gastos.Select(MapearADto);
        }
    }
}
