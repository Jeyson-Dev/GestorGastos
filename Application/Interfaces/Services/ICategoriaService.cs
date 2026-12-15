using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Categoria;

namespace Application.Interfaces.Services
{
    public interface ICategoriaService
    {
        Task<IEnumerable<CategoriaDto>> ObtenerPorUsuarioAsync(int usuarioId);
    }
}
