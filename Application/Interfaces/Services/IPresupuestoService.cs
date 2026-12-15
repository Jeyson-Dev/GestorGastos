using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Presupuesto;

namespace Application.Interfaces.Services
{
    public interface IPresupuestoService
    {
        Task<IEnumerable<PresupuestoDto>> ObtenerPorUsuarioAsync(int usuarioId);
    }
}
