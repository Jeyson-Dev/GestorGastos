using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface ICategoriaRepository
    {
        Task<Categoria?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<Categoria>> ObtenerPorUsuarioAsync(int usuarioId);
        Task<bool> ExisteNombreDuplicadoAsync(string nombre, int usuarioId, int? idExcluir = null); // idExcluir sirve para validar al editar
        Task<bool> TieneGastosAsociadosAsync(int categoriaId); // regla: no eliminar si tiene gastos
        Task AgregarAsync(Categoria categoria);
        void Eliminar(Categoria categoria);
        Task GuardarCambiosAsync();
        Task ReasignarGastosAsync(int categoriaOrigenId, int categoriaDestinoId);
    }
}
