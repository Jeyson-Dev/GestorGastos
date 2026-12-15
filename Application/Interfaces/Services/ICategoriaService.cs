using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categoria;

namespace Application.Interfaces.Services
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDto>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<CategoriaDto> CrearAsync(CategoriaRequestDto dto, int usuarioId);
        Task ActualizarAsync(int id, CategoriaRequestDto dto, int usuarioId);
        //Task EliminarAsync(int id, int usuarioId);
        Task EliminarConReasignacionAsync(int id, int? categoriaDestinoId, int usuarioId);
        
    }
}
