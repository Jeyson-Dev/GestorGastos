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
        Task<Presupuesto?> ObtenerPorCategoriaYMesAsync(int categoriaId, int mes, int anio, int usuarioId); // valida duplicado (CU08)
        Task AgregarAsync(Presupuesto presupuesto);
        void Eliminar(Presupuesto presupuesto);
        Task GuardarCambiosAsync();
    }
}
