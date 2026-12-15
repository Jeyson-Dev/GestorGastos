using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IGastoRepository
    {
        Task<Gasto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Gasto>> ObtenerPorUsuarioAsync(int usuarioId);
    }
}
