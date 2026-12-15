using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IMetodoPagoRepository
    {
        Task<MetodoPago?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<MetodoPago>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<bool> ExisteNombreDuplicadoAsync(string nombre, int usuarioId, int? idExcluir = null);
        Task<bool> TieneGastosAsociadosAsync(int metodoPagoId);
        Task AgregarAsync(MetodoPago metodoPago);
        void Eliminar(MetodoPago metodoPago);
        Task GuardarCambiosAsync();
    }
}
