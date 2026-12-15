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
        Task<IEnumerable<Gasto>> ObtenerPorCategoriaAsync(int categoriaId, int mes, int anio); // gasto acumulado por categoría
        Task AgregarAsync(Gasto gasto);
        Task AgregarRangoAsync(IEnumerable<Gasto> gastos); // para importación masiva (CU07)
        void Eliminar(Gasto gasto);
        Task GuardarCambiosAsync();
        Task<IEnumerable<Gasto>> ObtenerFiltradosAsync(int usuarioId, int? categoriaId, DateTime? desde, DateTime? hasta);
    }
}
