using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObtenerPorIdAsync(int id);
        Task<Usuario?> ObtenerPorEmailAsync(string email); // usado en login y validar duplicados
        Task<bool> ExisteEmailAsync(string email);
        Task AgregarAsync(Usuario usuario);
        Task GuardarCambiosAsync(); // hace efectivos los cambios trackeados por EF Core
    }
}
