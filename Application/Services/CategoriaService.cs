using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categoria;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<CategoriaDto>> ObtenerPorUsuarioAsync(int usuarioId)
        {
            var categorias = await _categoriaRepository.ObtenerPorUsuarioAsync(usuarioId);

            // Mapeo manual de Entidad -> DTO (nunca devuelves la entidad directamente)
            return categorias.Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Activo = c.Activo
            });
        }

        public async Task<CategoriaDto> CrearAsync(CategoriaRequestDto dto, int usuarioId)
        {
            if (await _categoriaRepository.ExisteNombreDuplicadoAsync(dto.Nombre, usuarioId))
                throw new BusinessRuleException("Ya existe una categoría con ese nombre");

            var categoria = new Categoria(dto.Nombre, usuarioId);

            await _categoriaRepository.AgregarAsync(categoria);
            await _categoriaRepository.GuardarCambiosAsync();

            return new CategoriaDto { Id = categoria.Id, Nombre = categoria.Nombre, Activo = categoria.Activo };
        }

        public async Task ActualizarAsync(int id, CategoriaRequestDto dto, int usuarioId)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Categoría no encontrada");

            // Verifica que la categoría le pertenezca al usuario que hace el request (restricción 1.2)
            if (categoria.UsuarioId != usuarioId)
                throw new NotFoundException("Categoría no encontrada");

            if (await _categoriaRepository.ExisteNombreDuplicadoAsync(dto.Nombre, usuarioId, id))
                throw new BusinessRuleException("Ya existe una categoría con ese nombre");

            categoria.CambiarNombre(dto.Nombre);
            if (dto.Activo) categoria.Activar(); else categoria.Desactivar();

            await _categoriaRepository.GuardarCambiosAsync();
        }

        //public async Task EliminarAsync(int id, int usuarioId)
        //{
        //    var categoria = await _categoriaRepository.ObtenerPorIdAsync(id)
        //        ?? throw new NotFoundException("Categoría no encontrada");

        //    if (categoria.UsuarioId != usuarioId)
        //        throw new NotFoundException("Categoría no encontrada");

        //    // Regla 2.3: impedir eliminar categorías con gastos asociados
        //    if (await _categoriaRepository.TieneGastosAsociadosAsync(id))
        //        throw new BusinessRuleException("No se puede eliminar una categoría con gastos asociados");

        //    _categoriaRepository.Eliminar(categoria);
        //    await _categoriaRepository.GuardarCambiosAsync();
        //}

        public async Task EliminarConReasignacionAsync(int id, int? categoriaDestinoId, int usuarioId)
        {
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(id)
                ?? throw new NotFoundException("Categoría no encontrada");

            if (categoria.UsuarioId != usuarioId)
                throw new NotFoundException("Categoría no encontrada");

            var tieneGastos = await _categoriaRepository.TieneGastosAsociadosAsync(id);

            if (tieneGastos)
            {
                // Si tiene gastos, es OBLIGATORIO indicar a dónde reasignarlos
                if (categoriaDestinoId is null)
                    throw new BusinessRuleException("Esta categoría tiene gastos asociados. Debe indicar una categoría destino para reasignarlos.");

                var destino = await _categoriaRepository.ObtenerPorIdAsync(categoriaDestinoId.Value)
                    ?? throw new ValidationException("La categoría destino no existe");
                if (destino.UsuarioId != usuarioId)
                    throw new ValidationException("La categoría destino no existe");
                if (destino.Id == categoria.Id)
                    throw new ValidationException("La categoría destino no puede ser la misma que se elimina");

                await _categoriaRepository.ReasignarGastosAsync(id, categoriaDestinoId.Value);
            }

            _categoriaRepository.Eliminar(categoria);
            await _categoriaRepository.GuardarCambiosAsync();
        }
    }
}
