using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.MetodoPago;

namespace Application.Interfaces.Services
{
    public interface IMetodoPagoService
    {
        Task<IEnumerable<MetodoPagoDto>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<MetodoPagoDto> CrearAsync(MetodoPagoRequestDto dto, int usuarioId);
        Task ActualizarAsync(int id, MetodoPagoRequestDto dto, int usuarioId);
        Task EliminarAsync(int id, int usuarioId);
    }
}
