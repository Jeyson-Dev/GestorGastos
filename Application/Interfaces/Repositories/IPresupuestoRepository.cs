using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IPresupuestoRepository
    {
        Task<Presupuesto?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Presupuesto>> ObtenerPorUsuarioAsync(int usuarioId);
    }
}
