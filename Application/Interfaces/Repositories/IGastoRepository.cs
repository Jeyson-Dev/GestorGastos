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
        Task<IEnumerable<Gasto>> ObtenerPorUsuarioYMesAsync(int usuarioId, int mes, int anio); // para reportes y presupuestos
    }
}
