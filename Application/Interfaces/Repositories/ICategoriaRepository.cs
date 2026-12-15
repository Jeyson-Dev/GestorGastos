using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface ICategoriaRepository
    {
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Categoria>> ObtenerPorUsuarioAsync(int usuarioId);
    }
}
