using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs.Gasto;

namespace Application.Interfaces.Services
{
    public interface IGastoService
    {
        Task<IEnumerable<GastoDto>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<GastoDto> ObtenerPorIdAsync(int id, int usuarioId);
        Task<GastoDto> CrearAsync(GastoRequestDto dto, int usuarioId);
        Task ActualizarAsync(int id, GastoRequestDto dto, int usuarioId);
        Task EliminarAsync(int id, int usuarioId);
        Task<IEnumerable<GastoDto>> ObtenerFiltradosAsync(int usuarioId, int? categoriaId, DateTime? desde, DateTime? hasta);
    }
}
