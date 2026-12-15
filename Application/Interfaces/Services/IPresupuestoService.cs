using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Presupuesto;

namespace Application.Interfaces.Services
{
    public interface IPresupuestoService
    {
        Task<IEnumerable<PresupuestoDto>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<PresupuestoDto> CrearAsync(PresupuestoRequestDto dto, int usuarioId);
        Task ActualizarAsync(int id, PresupuestoRequestDto dto, int usuarioId);
        Task EliminarAsync(int id, int usuarioId);
        Task<IEnumerable<PresupuestoDto>> ObtenerExcedidosAsync(int usuarioId, int mes, int anio);
    }
}
