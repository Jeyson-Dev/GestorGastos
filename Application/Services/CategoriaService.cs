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
    }
}
